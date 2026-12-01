package mono.android.incrementaldeployment;

import android.util.Log;
import dalvik.system.BaseDexClassLoader;
import defpackage.my1;
import java.io.File;
import java.lang.reflect.Field;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class IncrementalClassLoader extends ClassLoader {
    private final DelegateClassLoader delegateClassLoader;

    public IncrementalClassLoader(ClassLoader classLoader, String str, File file, String str2, List<String> list) {
        super(classLoader.getParent());
        this.delegateClassLoader = createDelegateClassLoader(file, str2, list, classLoader);
    }

    private static DelegateClassLoader createDelegateClassLoader(File file, String str, List<String> list, ClassLoader classLoader) {
        StringBuilder sb = new StringBuilder();
        boolean z = true;
        for (String str2 : list) {
            if (z) {
                z = false;
            } else {
                sb.append(File.pathSeparator);
            }
            sb.append(str2);
        }
        Log.v("IncrementalClassLoader", "Incremental dex path is ".concat(String.valueOf(sb)));
        Log.v("IncrementalClassLoader", "Native lib dir is " + str);
        return new DelegateClassLoader(sb.toString(), file, str, classLoader, 0);
    }

    public static void inject(ClassLoader classLoader, String str, File file, String str2, List<String> list) {
        setParent(classLoader, new IncrementalClassLoader(classLoader, str, file, str2, list));
    }

    private static void setParent(ClassLoader classLoader, ClassLoader classLoader2) {
        try {
            Field declaredField = ClassLoader.class.getDeclaredField("parent");
            declaredField.setAccessible(true);
            declaredField.set(classLoader, classLoader2);
        } catch (IllegalAccessException e) {
            my1.m(e);
        } catch (IllegalArgumentException e2) {
            my1.m(e2);
        } catch (NoSuchFieldException e3) {
            my1.m(e3);
        }
    }

    @Override // java.lang.ClassLoader
    public Class<?> findClass(String str) {
        return this.delegateClassLoader.findClass(str);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class DelegateClassLoader extends BaseDexClassLoader {
        public /* synthetic */ DelegateClassLoader(String str, File file, String str2, ClassLoader classLoader, int i) {
            this(str, file, str2, classLoader);
        }

        @Override // dalvik.system.BaseDexClassLoader, java.lang.ClassLoader
        public Class<?> findClass(String str) {
            return super.findClass(str);
        }

        private DelegateClassLoader(String str, File file, String str2, ClassLoader classLoader) {
            super(str, file, str2, classLoader);
        }
    }
}
