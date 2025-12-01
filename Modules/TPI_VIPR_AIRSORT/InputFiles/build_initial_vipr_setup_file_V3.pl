#!/perl
#################################################################
# Initial Vipr file creation script
# Created by: Jamie Laflin (STTD W/T PDE)
# Phone: 971-214-0430
# email: james.m.laflin@intel.com
#################################################################
# Verion 2 Vipr file creation script
# Modified by: Imtiyaz Hussain (Sort PDE)
# email: imtiyaz.hussain@intel.com
#################################################################
# Version 3 - .json vipr file creation script
# Created by Alyssa Licudine (MPE Sort)
# email: alyssa.licudine@intel.com
# This has the same function as ver2 but reformats data into .json format used in TORCH
# The user will just need to fill in info field that has <enter_here>
# The user will also need to fill out ShortsLimit and OpensLimit
#################################################################
# Version 2 of the script is created to address nested pingroups.
# Version 2 assumes:
# 		-all pin information is in <UPPERCASE>.
#			-Example: CC1_MS_STA
# 		-all nested group names are in <lowercase>.
#			-Example: vipr_pins_sjc
# V2 only updates the pingroups associative array with the nested
# pin value(s) instead of a nested pingroup name.
# Other enhancements to the script was to add run-time and make 
# script modular.
#
#
# More information about VIPR can be found on wiki:
# https://wiki.ith.intel.com/display/IntelTPWiki/VIPR
#################################################################
use Time::HiRes qw( time );
my $start = time();

$siteController = 0;
my @splitForPinsTemp = ();
my %pingroups = ();
%pins = ();

### Count command-line arguments passed to the script.
if ($#ARGV != 3) {
        $argCount = @ARGV;
        die ("Incorrect Number of arguments ".$argCount." for script\nUsage: build_initial_vipr_setup_file.pl <SOCfile> <PINfile> <PINGROUP> <OUTPUT>\n");
}

my $socFile = $ARGV[0];
my $pinFile = $ARGV[1];
my $calpins = $ARGV[2];
my $outputFile = $ARGV[3];
my $counter_for_U = 0;		# to report number of missing pins, either [U]nused in SOC file or any other reason.

### Section: Read SOC file -  from initial version (V1).
open (SOCFILE,$socFile) || die ("Unable to open Soc file $socFile");
while (<SOCFILE>) {
        if ($_ =~ /Resource.+dpin/i) {        
                $_ = <SOCFILE>;
                $_ = <SOCFILE>;
                while ($_ !~ /\s+\}/) {
                        ($pinName,$pinChannel) = $_ =~ /\s+([\w\_]+)\s+(\d+\.\d+)\;/;
                        $pins{$siteController}{$pinName} = $pinChannel;
                        $_ = <SOCFILE>;
                }
        }
        if ($_ =~ /SiteController\s+(\d+)/) {
                $siteController = $1;
        }
}
close SOCFILE;

### Section Read PIN file - from initial version (V1).
open (PIN,$pinFile) || die ("Unable to open pin file $pinFile");
while (<PIN>) {		
        if (/Group\s+(.+)\n/) {
			my $pinName = '';
            $pingroup = $1;
            $_ = <PIN>;
            $_ = <PIN>;
			while ($_ !~ /\s+\}/) {
					($pinName) = $_ =~ /\s*([\w\_]*)\,?/;
					$pingroups{$pingroup} .= $pinName.",";
					$_ = <PIN>;
			}
			# Remove the last comma appeneded above. If you dont do this, you will see empty lines in your output file.
			# $res holds just the return value of the operation, 1 in this case. We are not using this value. Just a placehoder for function return.
			$res = chop($pingroups{$pingroup});						
        }		
}

# Uptil this point, in case a pingroup in pingroupgs{} associative array has nested pinggroup(s) as its member(s), 
# the pingroup name will be mapped to nested pingroup name(s) which limits V1 script to build vipr.setup file.

# retrieve_pins() sub-routine drill down to the PIN_NAMES in case PINGROUP contains nested pingroups.
# $str_temp contains the comma-separted PIN_NAMES.
$str_temp = retrieve_pins($calpins);
$pingroups{$calpins} = $str_temp;

my @splitForPins = ();
if ($pingroups{$calpins} =~ /\w/) {		
	@splitForPins = split(/\,/,$pingroups{$calpins});
} else {			
		die ("Unable to find pingroup $calpins");
}
	
# Call routine to start writing VIPR.setup file.
write_vipr_setup_file();

# Calculate and print time taken for script run.
my $end = time();
print "\nTotal missing pins: $counter_for_U\n";
printf("\nTime taken for script run %.2f seconds\n", $end - $start);

WaitForKey();


##############################################################
##															
##		Below section for writing sub-routines only.		
##															
##############################################################

# retrievePins() subroutine to flatten out nested pingroups. 
sub retrieve_pins{
	my ($split_pin_array_element) = @_;				# Argument passed gets assigned.
	my $str_temp_pin = "";
	
	if ($split_pin_array_element =~ /[A-Z]/){		# Recursion breaks. The halting condition for the recursion is when it has found UPPERCASE/PIN_NAMES.
		return $split_pin_array_element;
	}
	else{
		if ($pingroups{$split_pin_array_element} =~ /\w/){		# found nested ping group.
		
			# if nested pin groups found, then split and store them in array
			# and iterate over recursively.
			my @splitForPinsTemp = split(/\,/,$pingroups{$split_pin_array_element});

			while ($elem=shift(@splitForPinsTemp)){						
				$str_temp_pin .= retrieve_pins($elem).",";				
			}
			# Remove the last comma appeneded above. If you dont do this, you will see empty lines in your output file.
			# $res_str holds just the return value of the operation, 1 in this case. We are not using this value just a placehoder for function return.
			$res_str = chop($str_temp_pin);
		}
		return $str_temp_pin;
	}
}

sub write_vipr_setup_file{
	open (VIPR_FILE,">$outputFile");
	# First things first
	print VIPR_FILE "{\n  ";
	print VIPR_FILE qq{"XIUs": [\n    };
	print VIPR_FILE "{\n      ";
	print VIPR_FILE qq{"Name": "<enter_here>",\n      };
	print VIPR_FILE qq{"Pins": [\n};

	# Write pin info.
	$counter_for_U = write_pin_info();



	print VIPR_FILE "      ],\n      ";
	print VIPR_FILE qq{"PinGroups": [\n}; 
	print VIPR_FILE "        {\n\t\t      ";
	print VIPR_FILE qq{"Name": "$calpins",\n\t\t      }; 
	print VIPR_FILE qq{"ShortsLimit": ,\n\t\t      };
	print VIPR_FILE qq{"OpensLimit": \n\t\t    };
	print VIPR_FILE "}\n\t\t  ]\n\t\t }\n\t ]\n }";
	#TODO: delete any comma that has a ] on the next line

	#print VIPR_FILE "# The following SIU name is used by EZA instance\n";
	#print VIPR_FILE "START XIU ZHEIGHTXIU ONEPOINT\n";
	#print VIPR_FILE "#ch_num                ch_name         baseline        cres_limit\n";

	# Write pin info. write_pin_info() returns number of missing pins.
	# $counter_for_U is declared global and over-writing this value cuz write_pin_info() is called
	# twice, so do not want to duplicate/double the value.
	#$counter_for_U = write_pin_info();

	#print VIPR_FILE "END XIU\n\n";
	
	close (VIPR_FILE);
}

sub write_pin_info{
	my $counter_for_U = 0;
	foreach $site (sort(keys(%pins))) {
		
        #print VIPR_FILE "#### SITE $site ####\n";
        foreach $pin ((@splitForPins)) {
                if ($pins{$site}{$pin} =~ /\w/) {
                        $temp = $pins{$site}{$pin};

                        ($jconnect,$channel) = $temp =~ /(\d+)\.(\d+)/;
                        if ($jconnect < 10 && $jconnect !~ /\d\d/) {
                                $jconnect = "0".$jconnect;
                                
                        }
                        if ($channel < 10 && $channel !~ /\d\d/) {
                                $channel = "0".$channel;
                        }
                       
                        if ($jconnect > 9){
                        	$temp = substr("$jconnect$channel",0);
                        }

                        if ($jconnect < 10){
                        	$temp = substr("$jconnect$channel",1);
                        }	
                       		
                       	
                       	#print "Jconnect: $jconnect\n";
                       	#print "Channel: $channel\n";
                       	#print "Pin: $pin\n";
                       	#print "temp: $temp\n\n";
                       	#print "With 1 offset is: $temp\n";
                      
                        #$temp2 = substr("$jconnect$channel",0);
                        #print "With 0 offset is: $temp2\n\n";

                        $length = length($pin);
                        #print "$length is word length for $pin\n";
                        $length /=8;
                        #print "NEW $length is word length for $pin\n";
                        $tabs = 3-$length;
                        $string = "        {\n\t\t      ";
                        $string .= qq{"Channel": $temp,\n\t\t      "Name": "$pin",\n};
                        $string .= qq{\t\t      "BaseReading": 0,\n\t\t      "ContactResistanceLimit": 999\n\t\t};
                   	
                   	if ("$pin" eq "$splitForPins[-1]"){
                   		$string .= "    }\n";
                   	}
                   	else{
                   		$string .= "    },\n";
                   	}
                        
                        print VIPR_FILE "$string";
                } elsif ($pingroups{$pin} =~ /\w/) {
                        print "Pingroup $pin was found\n";

                } else {
                        print "Pin $pin was not found. Could be marked as \[U\]nused in Socket file.\n";
						$counter_for_U++;
                }
        }
	}
	
	return $counter_for_U;
}

sub WaitForKey() {
    print "\nPress any key to continue...";
    chomp($key = <STDIN>);
}
