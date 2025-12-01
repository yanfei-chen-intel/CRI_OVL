import os
import datetime
import shutil
import py_compile
import time
import sys
import csv


test_name= []
alt_test_name = []
para_val = []
mtpl_new_content = ""
total_bypass = 0

# Add modules that need instance bypasses in here
# Only module mtpl in this list will be modified for offline load/init on runner
# Do not add modules here that are not necessary, by adding them here some instances will not be checked in runner
modules_to_edit = ['TPI_VIPR.mtpl',
                   'MIO_GDDR.mtpl',
                   'SIO_PCIE.mtpl',
                   'PTH_POWER.mtpl',
                   'TPI_SMP.mtpl',
                   'ARR_SOC.mtpl',
                   'SCN_SOC.mtpl',
                   ]

class CustomFlowGen:

    def custome_flow_xml(self):
        intro = "<!--\n"
        intro += "#==========================================================================================" + "\n"
        intro += "#| NAME           : Bypass test instance in .mtpl (ModifyTP.py)                           |" + "\n"
        intro += "#| GENERATED DATE : 06/22/2023                                                            |" + "\n"
        intro += "#| WRITE BY       : Tham, Chee Heong                                                      |" + "\n"
        intro += "#| REVISION       : 1.0                                                                   |" + "\n"
        intro += "#==========================================================================================" + "\n"
        intro += "-->\n"
        print(intro)
        self.find_mtpl()

    def find_mtpl(self):
        global mtpl_new_content
        global total_bypass
        os.chdir(".\Modules")
        fileExt = '.mtpl'
        for root, dirs, files in os.walk('.'):
            for file in files:  # loops through directories and files
                mtpl_new_content = ""
                if fileExt in file and '.mtpl_org' not in file and file in modules_to_edit:  # compares to your specified conditions
                    self.bypass_testclass(root, file)
                    if len(mtpl_new_content) > 0 :
                        if os.path.exists(root + "\\" + file + "_org"):
                            os.remove(root + "\\" + file + "_org")
                        os.rename(root + "\\" + file, root + "\\" + file + "_org")
                        outFile = open(root + "\\" + file, 'w')
                        outFile.write(mtpl_new_content)
                        outFile.close()
                        print("%10s %10s\n" % ("Edited: ", file))
        print("Total test instance bypassed = %s\n" % total_bypass)

    def bypass_testclass(self, root, file):
        global mtpl_new_content
        global total_bypass
        evg_test_flag = False
        contain_evg_flag = False
        prime_test_flag = False
        contain_prime_flag = False
        rd1 = open(root + "\\" + file, "r")
        rd2 = open(root + "\\" + file, "r")
        rd3 = open(root + "\\" + file, "r")
        rd4 = open(root + "\\" + file, "r")
        if "Test iCPatternModifyTest" in rd1.read() or "Test iCIPOTest" in rd2.read():
            contain_evg_flag = True

        rd1 = open(root + "\\" + file, "r")
        rd2 = open(root + "\\" + file, "r")
        if "Test PatConfigTC" in rd1.read() or "Test PrimePatConfigTestMethod" in rd2.read():
            contain_prime_flag = True

        fin = open(root + "\\" + file, 'r')
        if contain_evg_flag or contain_prime_flag:
            for index, line in enumerate(fin):
                if line.strip().startswith('#'):
                    mtpl_new_content += line
                    continue
                elif "Test iCPatternModifyTest" in line or "Test iCIPOTest" in line:
                    mtpl_new_content += line
                    evg_test_flag = True
                    # print("evg:%10s|%10s\n" % (file, line))
                elif "Test PatConfigTC" in line or "Test PrimePatConfigTestMethod" in line:
                    mtpl_new_content += line
                    prime_test_flag = True
                    # print("Prime:%10s|%10s\n" % (file, line))
                elif evg_test_flag and "bypass_global = \"1\"" in line:
                     mtpl_new_content += line
                     evg_test_flag = False
                elif prime_test_flag and "BypassPort = 1" in line:
                     mtpl_new_content += line
                     prime_test_flag = False
                elif evg_test_flag and "bypass_global=TPRules" in line.replace(" ", "") and "#" not in line:
                    mtpl_new_content += "	bypass_global = \"1\";\n"
                    evg_test_flag = False
                elif prime_test_flag and "BypassPort=TPRules" in line.replace(" ", "") and "#" not in line:
                    mtpl_new_content += "	BypassPort = 1;\n"
                    prime_test_flag = False
                # To remove duplicate BypassPort defs on the same test
                elif prime_test_flag and "BypassPort = -1" in line:
                    continue
                elif evg_test_flag and "}" in line:
                     mtpl_new_content += "	bypass_global = \"1\";\n"
                     mtpl_new_content += "}\n"
                     evg_test_flag = False
                     total_bypass += 1
                elif prime_test_flag and "}" in line:
                     mtpl_new_content += "	BypassPort = 1;\n"
                     mtpl_new_content += "}\n"
                     prime_test_flag = False
                     total_bypass += 1
                else:
                    mtpl_new_content += line


def main():
    m = CustomFlowGen()
    m.custome_flow_xml()

if __name__ == '__main__':
    main()
