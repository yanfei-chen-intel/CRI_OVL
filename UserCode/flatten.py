import glob
import re
import shutil
import os
import sys

# This is only currently supported for MV style programs (ENG_TP)
# Eventually could be updated to working on POR_TP as well...

class TorchFlatten:
    """
    Torch postprocess routines
    """
    # Set by set_repo_sha()
    repo_sha = ('none', 'not_available_set_by_torch_mv_or_tpbuild_only')

    def __init__(self):
        self.env_glob = './*TP/*/EnvironmentFile*.env'
        self.envs = glob.glob(self.env_glob)
        self.warnings = []
        self.tpproj = sys.argv[1]

    def main(self, bdeffix=True, nprtrigger=True):
        """Main Entry point"""
        self.startup_check()
        self.flatten(self.tpproj)

    def startup_check(self):
        """Make sure environment is ok"""
        self.common_checks(self.envs, self.env_glob, self.tpproj)
        
    def flatten(self,tpproj):
        
        # Need to do the following:
        # 1. Move files from TP folder to main folder
        # 2. Modify STPL file
        # 3. Modify env file
            
        # Move files around
        folders = [f'./ENG_TP/{tpproj}_DEBUG/', f'./Shared/Common/']
        destination = '.'

        for folder in folders:
            for file_name in os.listdir(folder):
                if os.path.isfile(os.path.join(folder, file_name)):
                    shutil.copy(os.path.join(folder, file_name), destination)
        
        try:
            shutil.copytree(os.path.join(f'./ENG_TP/{tpproj}_DEBUG/', 'ProgramFlowsTestPlan'), 'ProgramFlowsTestPlan')
        except:
            None
 
        shutil.rmtree('./POR_TP/', ignore_errors = True)
        shutil.rmtree('./ENG_TP/', ignore_errors = True)
        
        # Modify STPL
        # Read in the file
        with open(f'{tpproj}.stpl', 'r') as file :
          filedata = file.read()

        # Replace the target string
        filedata = filedata.replace('..\..', '.')

        # Write the file out again
        with open(f'{tpproj}.stpl', 'w') as file:
          file.write(filedata)            
        
        # Modify ENV
        with open(f'EnvironmentFile_!ENG!.env', 'r') as f:
            lines = f.readlines()
        with open(f'EnvironmentFile_!ENG!.env', 'w') as f:
            for line in lines:
                if not re.search('EnvironmentFile_Common', line):
                    f.write(line)        

        with open(f'EnvironmentFile_!ENG!.env') as f:
            f1 = f.read()
        with open(f'EnvironmentFile_Common.env') as f:
            f2 = f.read()
        with open(f'EnvironmentFile_!ENG!.env', 'w') as f:
            f.write(f2 + '\n' + f1)
        
        os.remove(f'EnvironmentFile_Common.env')
        

    @classmethod
    def common_checks(cls, envs, env_glob, tpproj):
        """
        Common checks across torch_postproc.py and torch_fixer.py
        :param envs: list of env
        :param env_glob: regex string
        :return:
        """
        # correct directory?
        if not(os.path.isfile('BaseTestPlan.tpl')):
                print(f'BaseTestPlan.tpl is not found in current directory: {os.getcwd()}',
                'Please cd to the root directory of testprogram where BaseTestPlan.tpl is.')
                exit(1)

        file_path = os.path.join('ENG_TP', f'{tpproj}_DEBUG', f'{tpproj}_DEBUG.tpproj')
        if not(os.path.isfile(file_path)):
                print(f'{tpproj}_DEBUG.tpproj is not found in current directory: [{os.getcwd()}')
                exit(1)
                
        #if os.path.isfile(f'CODEOWNERS') or os.path.isfile(f'.gitignore'):
        #    print(f'Please only run on exported debug ENG_TP.')
        #    exit(1)


if __name__ == '__main__':  # pragma: no cover
    obj = TorchFlatten()
    obj.main()
