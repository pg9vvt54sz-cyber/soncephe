# Xcode projesine kaynak dosyası ekler (xcodeproj, CocoaPods ile gelir): ruby dosya_ekle.rb <App.xcodeproj> <App klasöründeki dosya>
require 'xcodeproj'
p = Xcodeproj::Project.open(ARGV[0]); g = p.main_group.find_subpath('App', false); t = p.targets.find { |x| x.name == 'App' }
unless g.files.any? { |f| f.path == ARGV[1] }
  t.resources_build_phase.add_file_reference(g.new_file(ARGV[1])); p.save
end
