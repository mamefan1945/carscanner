package defpackage;

import android.os.Build;
import androidx.window.area.reflectionguard.ExtensionWindowAreaStatusRequirements;
import androidx.window.area.reflectionguard.WindowAreaComponentApi3Requirements;
import androidx.window.extensions.WindowExtensions;
import androidx.window.extensions.area.WindowAreaComponent;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class bq1 {
    public final ClassLoader a;
    public final WindowExtensions b;

    public bq1(ClassLoader classLoader) {
        this.a = classLoader;
        this.b = new cq1(classLoader).a();
    }

    public final WindowAreaComponent a() {
        boolean zA;
        ClassLoader classLoader = this.a;
        try {
            WindowExtensions windowExtensions = this.b;
            if (windowExtensions == null || !yj1.b("WindowExtensions#getWindowAreaComponent is not valid", new s2(windowExtensions, this, (byte) 3)) || Build.VERSION.SDK_INT < 29) {
                return null;
            }
            me2 me2Var = me2.INSTANCE;
            Class<?> clsLoadClass = classLoader.loadClass("androidx.window.extensions.area.WindowAreaComponent");
            clsLoadClass.getClass();
            l80.INSTANCE.getClass();
            int iA = l80.a();
            me2Var.getClass();
            boolean zA2 = false;
            if (iA <= 2) {
                zA = false;
            } else {
                yj1.INSTANCE.getClass();
                zA = yj1.a(clsLoadClass, WindowAreaComponentApi3Requirements.class);
            }
            if (!zA) {
                return null;
            }
            Class<?> clsLoadClass2 = classLoader.loadClass("androidx.window.extensions.area.ExtensionWindowAreaStatus");
            clsLoadClass2.getClass();
            if (l80.a() > 2) {
                yj1.INSTANCE.getClass();
                zA2 = yj1.a(clsLoadClass2, ExtensionWindowAreaStatusRequirements.class);
            }
            if (!zA2) {
                return null;
            }
            Class<?> clsLoadClass3 = classLoader.loadClass("androidx.window.extensions.area.ExtensionWindowAreaPresentation");
            clsLoadClass3.getClass();
            if (me2.a(l80.a(), clsLoadClass3)) {
                return this.b.getWindowAreaComponent();
            }
            return null;
        } catch (Throwable unused) {
            return null;
        }
    }
}
