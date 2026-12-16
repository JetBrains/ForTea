package com.jetbrains.fortea.run

import com.jetbrains.fortea.utils.T4TestHelper
import com.jetbrains.rider.test.annotations.Solution
import com.jetbrains.rider.test.shared.constants.TeamCityTags
import org.junit.jupiter.api.Tag
import org.junit.jupiter.api.Test

@Tag(TeamCityTags.Plugins.ForTea.General)
class T4RunFileInSubfolderTest : T4RunFileTestBase() {
  override fun createTestHelper() = T4TestHelper(project, templateDirectory = "Project/Subdirectory")

  @Solution("testThatFileInSubdirectoryCanBeExecuted")
  @Test fun testThatFileInSubdirectoryCanBeExecuted() = doTest(dumpCsproj = false)
  @Solution("testHostSpecificFileWithIncludeAndReference")
  @Test fun testHostSpecificFileWithIncludeAndReference() = doTest(dumpCsproj = false)
}