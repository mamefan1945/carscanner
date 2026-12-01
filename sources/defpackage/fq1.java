package defpackage;

import android.app.Activity;
import android.content.Context;
import androidx.window.extensions.WindowExtensionsProvider;
import androidx.window.extensions.layout.WindowLayoutComponent;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class fq1 {
    public final ClassLoader a;
    public final hs b;
    public final cq1 c;

    public fq1(ClassLoader classLoader, hs hsVar) {
        this.a = classLoader;
        this.b = hsVar;
        this.c = new cq1(classLoader);
    }

    public final WindowLayoutComponent a() {
        boolean zB = false;
        zB = false;
        zB = false;
        zB = false;
        zB = false;
        zB = false;
        zB = false;
        zB = false;
        if (this.c.b() && yj1.b("WindowExtensions#getWindowLayoutComponent is not valid", new dq1(this, (byte) 5)) && yj1.b("FoldingFeature class is not valid", new dq1(this, (byte) 1))) {
            l80.INSTANCE.getClass();
            int iA = l80.a();
            if (iA >= 1) {
                if (iA == 1) {
                    zB = c();
                } else if (iA < 5) {
                    zB = b();
                } else if (b() && yj1.b("DisplayFoldFeature is not valid", new dq1(this, zB ? (byte) 1 : (byte) 0)) && yj1.b("SupportedWindowFeatures is not valid", new dq1(this, (byte) 4)) && yj1.b("WindowLayoutComponent#getSupportedWindowFeatures is not valid", new dq1(this, (byte) 2))) {
                    zB = true;
                }
            }
        }
        if (!zB) {
            return null;
        }
        try {
            return WindowExtensionsProvider.getWindowExtensions().getWindowLayoutComponent();
        } catch (UnsupportedOperationException unused) {
            return null;
        }
    }

    public final boolean b() {
        if (!c()) {
            return false;
        }
        StringBuilder sb = new StringBuilder("WindowLayoutComponent#addWindowLayoutInfoListener(");
        sb.append(Context.class.getName());
        sb.append(", androidx.window.extensions.core.util.function.Consumer) is not valid");
        return yj1.b(sb.toString(), new eq1(this));
    }

    public final boolean c() {
        return yj1.b("WindowLayoutComponent#addWindowLayoutInfoListener(" + Activity.class.getName() + ", java.util.function.Consumer) is not valid", new dq1(this, (byte) 3));
    }
}
