package defpackage;

import androidx.window.extensions.embedding.DividerAttributes;
import java.lang.reflect.Method;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class jo1 extends tq0 implements Function0 {
    public static final jo1 INSTANCE = new jo1(0);

    /* JADX WARN: Code duplicated, block: B:23:0x0071  */
    @Override // kotlin.jvm.functions.Function0
    /* JADX INFO: renamed from: b, reason: merged with bridge method [inline-methods] */
    public final Boolean invoke() throws NoSuchMethodException {
        boolean z;
        Method method = DividerAttributes.class.getMethod("getDividerType", null);
        Method method2 = DividerAttributes.class.getMethod("getWidthDp", null);
        Method method3 = DividerAttributes.class.getMethod("getPrimaryMinRatio", null);
        Method method4 = DividerAttributes.class.getMethod("getPrimaryMaxRatio", null);
        Method method5 = DividerAttributes.class.getMethod("getDividerColor", null);
        if (b2.C(method, yj1.INSTANCE)) {
            Class cls = Integer.TYPE;
            if (b2.z(cls, method, cls) && b2.B(method2) && method2.getReturnType().equals(cls) && b2.B(method3)) {
                Class cls2 = Float.TYPE;
                if (b2.z(cls2, method3, cls2) && b2.B(method4) && method4.getReturnType().equals(cls2) && b2.B(method5) && method5.getReturnType().equals(cls)) {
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
