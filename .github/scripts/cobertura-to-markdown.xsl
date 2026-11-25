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
    integration Project name of the integration suite excluded from "unit tests only" figures. Default api-specs.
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
    <xsl:param name="integration" as="xs:string" select="'api-specs'"/>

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

    <!-- Directory with exactly one trailing slash, so collection() resolves it. -->
    <xsl:variable name="base-dir" as="xs:string"
                  select="if (ends-with($dir, '/')) then $dir else $dir || '/'"/>

    <!-- Line and branch counts for a set of classes, with lines de-duplicated by file and line number so code reported more than once is counted once. -->
    <xsl:function name="f:stats" as="map(xs:string, xs:integer)">
        <xsl:param name="classes" as="element(class)*"/>
        <xsl:variable name="per-line" as="map(xs:string, xs:integer)*">
            <xsl:for-each-group select="$classes/lines/line"
                                group-by="ancestor::class[1]/@filename || '#' || @number">
                <!-- condition-coverage="50% (1/2)" -> covered/valid -->
                <xsl:variable name="cc" select="current-group()[lower-case(@branch) = 'true']
                                                /@condition-coverage[matches(., '\(\d+/\d+\)')]"/>
                <xsl:sequence select="map {
                  'hit': if (max(current-group() ! xs:integer(@hits)) gt 0) then 1 else 0,
                  'bc': max((0, $cc ! xs:integer(replace(., '^.*\((\d+)/\d+\).*$', '$1')))),
                  'bv': max((0, $cc ! xs:integer(replace(., '^.*\(\d+/(\d+)\).*$', '$1'))))
                }"/>
            </xsl:for-each-group>
        </xsl:variable>
        <xsl:sequence select="map {
          'lc': xs:integer(sum($per-line ! .?hit)),
          'lv': count($per-line),
          'bc': xs:integer(sum($per-line ! .?bc)),
          'bv': xs:integer(sum($per-line ! .?bv))
        }"/>
    </xsl:function>

    <!-- Fold compiler-generated async state machines (Parent.<Method>d__N) into Parent. -->
    <xsl:function name="f:class-name" as="xs:string">
        <xsl:param name="name" as="xs:string"/>
        <xsl:sequence select="replace($name, '[/.]?&lt;[^&lt;&gt;]+&gt;d__\d+.*$', '')"/>
    </xsl:function>

    <!-- The four coverage columns: line %, lines, branch %, branches. -->
    <xsl:function name="f:cells" as="xs:string">
        <xsl:param name="st" as="map(xs:string, xs:integer)"/>
        <!-- Compare the rounded figure, so 49.96% (shown as 50.0%) is not flagged. -->
        <xsl:variable name="low" select="$st?lv gt 0 and
            xs:double(format-number(100 * $st?lc div $st?lv, '0.0')) lt $threshold"/>
        <xsl:sequence select="f:pct($st?lc, $st?lv) || (if ($low) then ' (low)' else '')
            || ' | ' || $st?lc || '/' || $st?lv
            || ' | ' || f:pct($st?bc, $st?bv) || ' | ' || $st?bc || '/' || $st?bv"/>
    </xsl:function>

    <xsl:function name="f:project-name" as="xs:string">
        <xsl:param name="node" as="node()"/>
        <xsl:variable name="parts" select="tokenize(base-uri($node), '/')"/>
        <xsl:variable name="base" select="replace($parts[last()], '\.cobertura\.xml$', '')"/>
        <!-- Biergarten.Api.Specs writes coverage.cobertura.xml inside api-specs/: use the folder. -->
        <xsl:sequence select="if ($base = 'coverage') then $parts[last() - 1] else $base"/>
    </xsl:function>

    <!-- A container ID (e.g. eaeff08d943d) is not a meaningful project name. -->
    <xsl:function name="f:is-container-id" as="xs:boolean">
        <xsl:param name="name" as="xs:string"/>
        <xsl:sequence select="matches($name, '^[0-9a-f]{12}([0-9a-f]{52})?$')"/>
    </xsl:function>

    <!-- The coverage tool leaves a working copy of each report under _<host>_<timestamp>/In/<host>/. -->
    <xsl:function name="f:is-working-copy" as="xs:boolean">
        <xsl:param name="doc" as="document-node()"/>
        <xsl:sequence select="matches(base-uri($doc), '/_[^/]+/In/')"/>
    </xsl:function>

    <!-- Identity of a report, used to drop byte-for-byte copies of the same run. -->
    <xsl:function name="f:signature" as="xs:string">
        <xsl:param name="doc" as="document-node()"/>
        <xsl:sequence select="string-join($doc/coverage/(@timestamp, @lines-valid, @lines-covered), '|')"/>
    </xsl:function>

    <!-- ===== Entry point ===== -->

    <xsl:template name="main">
        <!-- Working copies are skipped outright, and the signature check catches any other duplicate, preferring named reports over container-ID folders. -->
        <xsl:variable name="unique" as="document-node()*">
            <xsl:variable name="all" as="document-node()*">
                <xsl:perform-sort select="collection($base-dir || '?select=*.cobertura.xml;recurse=yes')[coverage][not(f:is-working-copy(.))]">
                    <xsl:sort select="f:is-container-id(f:project-name(.))"/>
                    <xsl:sort select="f:project-name(.)"/>
                    <xsl:sort select="base-uri(.)"/>
                </xsl:perform-sort>
            </xsl:variable>
            <xsl:sequence select="for $i in 1 to count($all)
                return $all[$i][not(some $p in $all[position() lt $i] satisfies f:signature($p) = f:signature($all[$i]))]"/>
        </xsl:variable>
        <xsl:variable name="reports" as="document-node()*">
            <xsl:perform-sort select="$unique">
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
                <xsl:text expand-text="yes">| **Total** | {f:cells(f:stats($reports ! coverage/packages/package/classes/class))} |&#10;&#10;</xsl:text>
                <xsl:text expand-text="yes">(low) marks line coverage below {$threshold}%.&#10;&#10;</xsl:text>
                <xsl:call-template name="merged-packages">
                    <xsl:with-param name="reports" select="$reports"/>
                </xsl:call-template>
                <xsl:apply-templates select="$reports ! coverage"/>
            </xsl:otherwise>
        </xsl:choose>
    </xsl:template>

    <!-- ===== Packages merged across every report ===== -->

    <xsl:template name="merged-packages">
        <xsl:param name="reports" as="document-node()*"/>
        <xsl:text>## Packages (all reports merged)&#10;&#10;</xsl:text>
        <xsl:text expand-text="yes">Each source line is counted once. "Unit tests only" leaves out the `{$integration}` report.&#10;&#10;</xsl:text>
        <xsl:text>| Package | Line coverage | Lines | Branch coverage | Branches | Unit tests only | Unit lines |&#10;</xsl:text>
        <xsl:text>| --- | ---: | ---: | ---: | ---: | ---: | ---: |&#10;</xsl:text>
        <xsl:variable name="rows" as="map(*)*">
            <xsl:for-each-group select="$reports ! coverage/packages/package" group-by="string(@name)">
                <xsl:variable name="all" select="f:stats(current-group()/classes/class)"/>
                <xsl:variable name="unit" select="f:stats(current-group()[f:project-name(root(.)) ne $integration]/classes/class)"/>
                <xsl:sequence select="map { 'name': current-grouping-key(), 'all': $all, 'unit': $unit }"/>
            </xsl:for-each-group>
        </xsl:variable>
        <!-- Largest unit-test gap first. -->
        <xsl:for-each select="sort($rows, (), function($r) { -($r?all?lc - $r?unit?lc) })">
            <xsl:text expand-text="yes">| {f:cell(?name)} | {f:cells(?all)} | {f:pct(?unit?lc, ?unit?lv)} | {?unit?lc}/{?unit?lv} |&#10;</xsl:text>
        </xsl:for-each>
        <xsl:text>&#10;</xsl:text>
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

                <!-- Classes are grouped by (folded) name; fully covered ones are left out. -->
                <xsl:variable name="all-classes" as="map(*)*">
                    <xsl:for-each-group select="$classes[lines/line]" group-by="f:class-name(string(@name))">
                        <xsl:sequence select="map { 'name': current-grouping-key(), 'st': f:stats(current-group()) }"/>
                    </xsl:for-each-group>
                </xsl:variable>
                <xsl:variable name="ranked" as="map(*)*">
                    <xsl:perform-sort select="$all-classes[?st?lc lt ?st?lv]">
                        <xsl:sort select="?st?lc div ?st?lv"/>
                        <xsl:sort select="?st?lv" order="descending"/>
                        <xsl:sort select="?name"/>
                    </xsl:perform-sort>
                </xsl:variable>

                <xsl:choose>
                    <xsl:when test="empty($ranked)">
                        <xsl:text>_All classes are fully covered._&#10;</xsl:text>
                    </xsl:when>
                    <xsl:otherwise>
                        <xsl:text expand-text="yes">### Lowest-covered classes (top {min((count($ranked), $max-classes))} of {count($ranked)} below 100%)&#10;&#10;</xsl:text>
                        <xsl:text>| Class | Line coverage | Lines | Branch coverage | Branches |&#10;</xsl:text>
                        <xsl:text>| --- | ---: | ---: | ---: | ---: |&#10;</xsl:text>
                        <xsl:for-each select="subsequence($ranked, 1, $max-classes)">
                            <xsl:text expand-text="yes">| `{f:cell(?name)}` | {f:cells(?st)} |&#10;</xsl:text>
                        </xsl:for-each>
                    </xsl:otherwise>
                </xsl:choose>
                <xsl:text>&#10;</xsl:text>
            </xsl:otherwise>
        </xsl:choose>
    </xsl:template>

</xsl:stylesheet>
