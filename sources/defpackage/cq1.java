package defpackage;

import androidx.window.extensions.WindowExtensions;
import androidx.window.extensions.WindowExtensionsProvider;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class cq1 {
    public final ClassLoader a;

    public cq1(ClassLoader classLoader) {
        this.a = classLoader;
    }

    public final WindowExtensions a() {
        boolean z;
        try {
            yj1.INSTANCE.getClass();
            try {
                this.a.loadClass("androidx.window.extensions.WindowExtensionsProvider").getClass();
                z = true;
            } catch (ClassNotFoundException | NoClassDefFoundError unused) {
                z = false;
            }
            if (z && b()) {
                return WindowExtensionsProvider.getWindowExtensions();
            }
            return null;
        } catch (Exception unused2) {
            return null;
        }
    }

    public final boolean b() {
        yj1.INSTANCE.getClass();
        try {
            this.a.loadClass("androidx.window.extensions.WindowExtensionsProvider").getClass();
            return yj1.b("WindowExtensionsProvider#getWindowExtensions is not valid", new ee0(this, (byte) 1));
        } catch (ClassNotFoundException | NoClassDefFoundError unused) {
            return false;
        }
    }
}
