package defpackage;

import android.app.Activity;
import java.lang.reflect.Method;
import java.lang.reflect.Modifier;
import java.util.Set;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class bo1 extends tq0 implements Function0 {
    public final /* synthetic */ byte b;
    public final /* synthetic */ qp1 c;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ bo1(qp1 qp1Var, byte b) {
        super(0);
        this.b = b;
        this.c = qp1Var;
    }

    @Override // kotlin.jvm.functions.Function0
    public final Object invoke() throws NoSuchMethodException, ClassNotFoundException {
        byte b = this.b;
        boolean z = false;
        Class clsD = null;
        qp1 qp1Var = this.c;
        switch (b) {
            case 0:
                Class<?> clsLoadClass = qp1Var.d.a.loadClass("androidx.window.extensions.WindowExtensions");
                clsLoadClass.getClass();
                Method method = clsLoadClass.getMethod("getActivityEmbeddingComponent", null);
                Class clsB = qp1Var.b();
                if (b2.C(method, yj1.INSTANCE) && method.getReturnType().equals(clsB)) {
                    z = true;
                }
                return Boolean.valueOf(z);
            case 1:
                Method method2 = qp1Var.b().getMethod("clearEmbeddedActivityWindowInfoCallback", null);
                yj1 yj1Var = yj1.INSTANCE;
                method2.getClass();
                yj1Var.getClass();
                return Boolean.valueOf(Modifier.isPublic(method2.getModifiers()));
            case 2:
                Method method3 = qp1Var.b().getMethod("clearSplitInfoCallback", null);
                yj1 yj1Var2 = yj1.INSTANCE;
                method3.getClass();
                yj1Var2.getClass();
                return Boolean.valueOf(Modifier.isPublic(method3.getModifiers()));
            case 3:
                Method method4 = qp1Var.b().getMethod("invalidateTopVisibleSplitAttributes", null);
                yj1 yj1Var3 = yj1.INSTANCE;
                method4.getClass();
                yj1Var3.getClass();
                return Boolean.valueOf(Modifier.isPublic(method4.getModifiers()));
            case 4:
                Method method5 = qp1Var.b().getMethod("isActivityEmbedded", Activity.class);
                if (b2.C(method5, yj1.INSTANCE)) {
                    Class cls = Boolean.TYPE;
                    if (b2.z(cls, method5, cls)) {
                        z = true;
                    }
                }
                return Boolean.valueOf(z);
            case 5:
                Method method6 = qp1Var.b().getMethod("setEmbeddingRules", Set.class);
                yj1 yj1Var4 = yj1.INSTANCE;
                method6.getClass();
                yj1Var4.getClass();
                return Boolean.valueOf(Modifier.isPublic(method6.getModifiers()));
            default:
                try {
                    clsD = qp1Var.b.d();
                    break;
                } catch (ClassNotFoundException unused) {
                }
                if (clsD == null) {
                    return Boolean.FALSE;
                }
                Method method7 = qp1Var.b().getMethod("setSplitInfoCallback", clsD);
                yj1 yj1Var5 = yj1.INSTANCE;
                method7.getClass();
                yj1Var5.getClass();
                return Boolean.valueOf(Modifier.isPublic(method7.getModifiers()));
        }
    }
}
