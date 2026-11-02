<?xml version="1.0" encoding="UTF-8"?>
<!--
  Cobertura -> Markdown (XSLT 3.0)

  Reads every *.cobertura.xml beneath a directory and writes a single Markdown
  report: an overall summary, then a per-project package and class breakdown.

  Run (Saxon-HE 12+ or any XSLT 3.0 processor):
    java -cp "saxon/*" net.sf.saxon.Transform -xsl:cobertura-to-markdown.xsl \
         -it:main dir=file:///path/to/test-results/ > coverage.md

  Parameters:
    dir        Base URI of the directory to scan (must end with "/").
    threshold  Line-coverage % below which a row is flagged. Default 50.
    max-classes Maximum classes listed per project, lowest coverage first. Default 15.
-->
<xsl:stylesheet version="3.0"
    xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
    xmlns:xs="http://www.w3.org/2001/XMLSchema"
    xmlns:f="urn:biergarten:coverage"
    exclude-result-prefixes="xs f">

    <xsl:output method="text" encoding="UTF-8"/>

    <xsl:param name="dir" as="xs:string" required="yes"/>
    <xsl:param name="threshold" as="xs:double" select="50"/>
    <xsl:param name="max-classes" as="xs:integer" select="15"/>

    <!-- ===== Helpers ===== -->

    <xsl:function name="f:pct" as="xs:string">
        <xsl:param name="covered" as="xs:integer"/>
        <xsl:param name="valid" as="xs:integer"/>
        <xsl:sequence select="if ($valid = 0) then 'n/a'
                              else format-number(100 * $covered div $valid, '0.0') || '%'"/>
    </xsl:function>

    <xsl:function name="f:cell" as="xs:string">
        <xsl:param name="s" as="xs:string"/>
        <xsl:sequence select="replace(replace($s, '\|', '\\|'), '[\r\n]+', ' ')"/>
    </xsl:function>

    <!-- Line and branch counts for a set of classes, derived only from <line> data. -->
    <xsl:function name="f:stats" as="map(xs:string, xs:integer)">
        <xsl:param name="classes" as="element(class)*"/>
        <xsl:variable name="lines" select="$classes/lines/line"/>
        <!-- condition-coverage="50% (1/2)" -> covered/valid -->
        <xsl:variable name="cc" select="$lines[@branch = 'true']/@condition-coverage[matches(., '\(\d+/\d+\)')]"/>
        <xsl:sequence select="map {
          'lc': count($lines[xs:integer(@hits) gt 0]),
          'lv': count($lines),
          'bc': xs:integer(sum($cc ! xs:integer(replace(., '^.*\((\d+)/\d+\).*$', '$1')))),
          'bv': xs:integer(sum($cc ! xs:integer(replace(., '^.*\(\d+/(\d+)\).*$', '$1'))))
        }"/>
    </xsl:function>

    <!-- The four coverage columns: line %, lines, branch %, branches. -->
    <xsl:function name="f:cells" as="xs:string">
        <xsl:param name="st" as="map(xs:string, xs:integer)"/>
        <xsl:variable name="low" select="$st?lv gt 0 and 100 * $st?lc div $st?lv lt $threshold"/>
        <xsl:sequence select="f:pct($st?lc, $st?lv) || (if ($low) then ' (low)' else '')
            || ' | ' || $st?lc || '/' || $st?lv
            || ' | ' || f:pct($st?bc, $st?bv) || ' | ' || $st?bc || '/' || $st?bv"/>
    </xsl:function>

    <xsl:function name="f:project-name" as="xs:string">
        <xsl:param name="node" as="node()"/>
        <xsl:variable name="uri" select="base-uri($node)"/>
        <xsl:variable name="base" select="replace(tokenize($uri, '/')[last()], '\.cobertura\.xml$', '')"/>
        <!-- API.Specs writes coverage.cobertura.xml inside api-specs/: use the folder. -->
        <xsl:sequence select="if ($base = 'coverage') then tokenize($uri, '/')[last() - 1] else $base"/>
    </xsl:function>

    <!-- ===== Entry point ===== -->

    <xsl:template name="main">
        <xsl:variable name="reports" as="document-node()*">
            <xsl:perform-sort select="collection($dir || '?select=*.cobertura.xml;recurse=yes')[coverage]">
                <xsl:sort select="f:project-name(.)"/>
            </xsl:perform-sort>
        </xsl:variable>

        <xsl:text># Backend code coverage&#10;&#10;</xsl:text>
        <xsl:choose>
            <xsl:when test="empty($reports)">
                <xsl:text>_No `*.cobertura.xml` reports were found._&#10;</xsl:text>
            </xsl:when>
            <xsl:otherwise>
                <xsl:text>## Summary&#10;&#10;</xsl:text>
                <xsl:text>| Project | Line coverage | Lines | Branch coverage | Branches |&#10;</xsl:text>
                <xsl:text>| --- | ---: | ---: | ---: | ---: |&#10;</xsl:text>
                <xsl:for-each select="$reports">
                    <xsl:text expand-text="yes">| {f:cell(f:project-name(.))} | {f:cells(f:stats(coverage/packages/package/classes/class))} |&#10;</xsl:text>
                </xsl:for-each>
                <xsl:text expand-text="yes">| **Total** | {f:cells(f:stats($reports/coverage/packages/package/classes/class))} |&#10;&#10;</xsl:text>
                <xsl:text expand-text="yes">(low) marks line coverage below {$threshold}%.&#10;&#10;</xsl:text>
                <xsl:apply-templates select="$reports/coverage"/>
            </xsl:otherwise>
        </xsl:choose>
    </xsl:template>

    <!-- ===== One project ===== -->

    <xsl:template match="coverage">
        <xsl:variable name="classes" select="packages/package/classes/class"/>
        <xsl:text expand-text="yes">## {f:cell(f:project-name(.))}&#10;&#10;</xsl:text>
        <xsl:choose>
            <xsl:when test="empty($classes)">
                <xsl:text>_No instrumented classes._&#10;&#10;</xsl:text>
            </xsl:when>
            <xsl:otherwise>
                <xsl:text>### Packages&#10;&#10;</xsl:text>
                <xsl:text>| Package | Line coverage | Lines | Branch coverage | Branches |&#10;</xsl:text>
                <xsl:text>| --- | ---: | ---: | ---: | ---: |&#10;</xsl:text>
                <xsl:for-each select="packages/package">
                    <xsl:sort select="@name"/>
                    <xsl:text expand-text="yes">| {f:cell(@name)} | {f:cells(f:stats(classes/class))} |&#10;</xsl:text>
                </xsl:for-each>
                <xsl:text>&#10;</xsl:text>

                <!-- Stats are computed once per class, then ranked. -->
                <xsl:variable name="ranked" as="map(*)*">
                    <xsl:perform-sort select="$classes[lines/line] ! map { 'name': string(@name), 'st': f:stats(.) }">
                        <xsl:sort select="?st?lc div ?st?lv"/>
                        <xsl:sort select="?st?lv" order="descending"/>
                        <xsl:sort select="?name"/>
                    </xsl:perform-sort>
                </xsl:variable>

                <xsl:text expand-text="yes">### Lowest-covered classes (top {min((count($ranked), $max-classes))} of {count($ranked)})&#10;&#10;</xsl:text>
                <xsl:text>| Class | Line coverage | Lines | Branch coverage | Branches |&#10;</xsl:text>
                <xsl:text>| --- | ---: | ---: | ---: | ---: |&#10;</xsl:text>
                <xsl:for-each select="subsequence($ranked, 1, $max-classes)">
                    <xsl:text expand-text="yes">| `{f:cell(?name)}` | {f:cells(?st)} |&#10;</xsl:text>
                </xsl:for-each>
                <xsl:text>&#10;</xsl:text>
            </xsl:otherwise>
        </xsl:choose>
    </xsl:template>

</xsl:stylesheet>
