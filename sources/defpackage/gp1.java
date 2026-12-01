package defpackage;

import androidx.window.extensions.embedding.SplitPinRule;
import java.lang.reflect.Method;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class gp1 extends tq0 implements Function0 {
    public final /* synthetic */ qp1 b;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public gp1(qp1 qp1Var) {
        super(0);
        this.b = qp1Var;
    }

    @Override // kotlin.jvm.functions.Function0
    /* JADX INFO: renamed from: b, reason: merged with bridge method [inline-methods] */
    public final Boolean invoke() throws NoSuchMethodException {
        Method method = SplitPinRule.class.getMethod("isSticky", null);
        qp1 qp1Var = this.b;
        Class clsB = qp1Var.b();
        boolean z = false;
        Class<?> cls = Integer.TYPE;
        Method method2 = clsB.getMethod("pinTopActivityStack", cls, SplitPinRule.class);
        Method method3 = qp1Var.b().getMethod("unpinTopActivityStack", cls);
        if (b2.C(method, yj1.INSTANCE)) {
            Class cls2 = Boolean.TYPE;
            if (b2.z(cls2, method, cls2) && b2.B(method2) && method2.getReturnType().equals(cls2) && b2.B(method3)) {
                z = true;
            }
        }
        return Boolean.valueOf(z);
    }
}
