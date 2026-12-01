package defpackage;

import androidx.window.extensions.embedding.SplitPairRule;
import java.lang.reflect.Method;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class so1 extends tq0 implements Function0 {
    public static final so1 INSTANCE = new so1(0);

    /* JADX WARN: Code duplicated, block: B:15:0x0045  */
    @Override // kotlin.jvm.functions.Function0
    /* JADX INFO: renamed from: b, reason: merged with bridge method [inline-methods] */
    public final Boolean invoke() throws NoSuchMethodException {
        boolean z;
        Method method = SplitPairRule.class.getMethod("getFinishPrimaryWithSecondary", null);
        Method method2 = SplitPairRule.class.getMethod("getFinishSecondaryWithPrimary", null);
        Method method3 = SplitPairRule.class.getMethod("shouldClearTop", null);
        if (b2.C(method, yj1.INSTANCE)) {
            Class cls = Integer.TYPE;
            if (b2.z(cls, method, cls) && b2.B(method2) && method2.getReturnType().equals(cls) && b2.B(method3)) {
                Class cls2 = Boolean.TYPE;
                if (b2.z(cls2, method3, cls2)) {
                    z = true;
                } else {
                    z = false;
                }
            } else {
                z = false;
            }
        } else {
            z = false;
        }
        return Boolean.valueOf(z);
    }
}
