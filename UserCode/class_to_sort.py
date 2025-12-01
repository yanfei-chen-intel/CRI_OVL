import re
import shutil
import os
import ntpath


mtpls = ['SIO_BSCAN',
         'SIO_LEAKAGE',
         'SIO_VIXVOX',
         'SIO_PCIE',
         'SIO_DP',
         'SIO_AUX',
         'SIO_HDMI',
         'PTH_POWER',
         'PTH_DIODE',
         'PTH_DTS_GPU',
		 'CLK_ADPLL',
		 'CLK_LJPLL',
		 'CLK_RINGPLL',
         'PTH_ACM',
         ]

# TODO:
# 1. Run Cake fix EDC counters cake script on each mtpl
# 2. Run cake MTPL unique bins and counters auto

bins = []
path, script = os.path.split(os.path.abspath(__file__))
print(path)

for mtpl in mtpls:

    shutil.copyfile(f"{path}/../Modules/{mtpl}/{mtpl}.mtpl", f"{mtpl}.mtpl")
    input_file = open(f"{mtpl}.mtpl", "r")
    output_file = open(f"{path}/../Modules/{mtpl}/{mtpl}.mtpl", "w")

    lines  = input_file.readlines()


    patterns = [r'(.*)(n|p)9[09](\d{6})_(.*)',
                r'(.*)(SoftBins.b)90(\d{6})_(.*)']
                
    replace = [["b90999901_fail_ALLMODULE_NA_FAIL_DPS_ALARM_NA", "b99010001_fail_FAIL_DPS_ALARM"],
               ["b90989801_fail_ALLMODULE_NA_FAIL_SYSTEM_SOFTWARE_NA", "b98010001_fail_FAIL_SYSTEM_SOFTWARE"]]
               
    dup = r'(.*)(SoftBins.b)(\d{6})(\d\d)_(.*)'

    for line in lines:

        for p in patterns:
            line = re.sub(p, lambda match: f"{match.group(1)}{match.group(2)}{match.group(3)}00_{match.group(4)}", line)
        for r in replace:
            line = line.replace(r[0], r[1])
            
        # TODO - autom increment the 00 on clas converted bins and counters....
        # m = re.match(dup, line)
        # if m and not m.group(3).startswith("99") and not m.group(3).startswith("98"):
            # print(f"{m.group(3)}...{m.group(4)}")
            # if m.group(3) in bins:
                # print (f"Duplicate updating...{m.group(2)}")
                # m1 = re.s
                # line = re.sub(dup, lambda match: f"{match.group(1)}{match.group(2)}{match.group(3)}00_{match.group(4)}", line)
            # else:
                # bins.append(m.group(2))
                
        output_file.write(line)


    input_file.close() 
    os.remove(f"{mtpl}.mtpl")
    output_file.close()


