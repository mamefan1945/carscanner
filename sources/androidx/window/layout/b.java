package androidx.window.layout;

import androidx.window.extensions.layout.WindowLayoutComponent;
import defpackage.e80;
import defpackage.f80;
import defpackage.fq1;
import defpackage.g80;
import defpackage.hs;
import defpackage.i80;
import defpackage.j80;
import defpackage.k80;
import defpackage.l80;
import defpackage.tq0;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b extends tq0 implements Function0 {
    public static final b INSTANCE = new b(0);

    @Override // kotlin.jvm.functions.Function0
    public final Object invoke() {
        WindowLayoutComponent windowLayoutComponentA;
        try {
            ClassLoader classLoader = WindowInfoTracker.class.getClassLoader();
            fq1 fq1Var = classLoader != null ? new fq1(classLoader, new hs(classLoader)) : null;
            if (fq1Var == null || (windowLayoutComponentA = fq1Var.a()) == null) {
                return null;
            }
            e80 e80Var = f80.Companion;
            classLoader.getClass();
            hs hsVar = new hs(classLoader);
            e80Var.getClass();
            l80.INSTANCE.getClass();
            int iA = l80.a();
            if (iA >= 6) {
                return new k80(windowLayoutComponentA, hsVar);
            }
            if (iA >= 2) {
                return new j80(windowLayoutComponentA, hsVar);
            }
            return iA == 1 ? new i80(windowLayoutComponentA, hsVar) : new g80();
        } catch (Throwable unused) {
            WindowInfoTracker.Companion companion = WindowInfoTracker.Companion.a;
            return null;
        }
    }
}
