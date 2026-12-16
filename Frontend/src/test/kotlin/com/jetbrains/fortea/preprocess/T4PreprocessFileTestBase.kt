package com.jetbrains.fortea.preprocess

import com.jetbrains.fortea.inTests.preprocessFile
import com.jetbrains.fortea.utils.T4TestHelper
import com.jetbrains.rider.protocol.protocol
import com.jetbrains.rider.test.base.PerTestSolutionTestBase
import org.junit.jupiter.api.AfterEach
import org.junit.jupiter.api.BeforeEach

abstract class T4PreprocessFileTestBase : PerTestSolutionTestBase() {
  private var helper: T4TestHelper? = null

  protected fun doTest(dumpCsproj: Boolean = false) {
    project.protocol.preprocessFile(helper!!.t4FileLocation)
    helper!!.saveSolution(project)
    helper!!.dumpExecutionResult(printer = {
      it.replace("""#line (?<lineNumber>\d+) ".*[/\\](?<fileName>[^\\/\"]+)"""".toRegex()) { match ->
        "#line ${match.groups["lineNumber"]!!.value} \".../${match.groups["fileName"]!!.value}\""
      }
    })
    if (dumpCsproj) helper!!.dumpCsprojContents()
  }

  @BeforeEach
  open fun setUp() {
    helper = T4TestHelper(project)
  }

  @AfterEach
  fun tearDown() {
    helper = null
  }
}