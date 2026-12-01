package defpackage;

import android.content.res.Configuration;
import androidx.window.extensions.embedding.SplitAttributes;
import androidx.window.extensions.embedding.SplitAttributesCalculatorParams;
import androidx.window.extensions.layout.WindowLayoutInfo;
import java.lang.reflect.Method;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class mo1 extends tq0 implements Function0 {
    public static final mo1 INSTANCE = new mo1(0);

    /* JADX WARN: Code duplicated, block: B:27:0x0095  */
    @Override // kotlin.jvm.functions.Function0
    /* JADX INFO: renamed from: b, reason: merged with bridge method [inline-methods] */
    public final Boolean invoke() throws NoSuchMethodException {
        boolean z;
        Method method = SplitAttributesCalculatorParams.class.getMethod("getParentWindowMetrics", null);
        Method method2 = SplitAttributesCalculatorParams.class.getMethod("getParentConfiguration", null);
        Method method3 = SplitAttributesCalculatorParams.class.getMethod("getDefaultSplitAttributes", null);
        Method method4 = SplitAttributesCalculatorParams.class.getMethod("areDefaultConstraintsSatisfied", null);
        Method method5 = SplitAttributesCalculatorParams.class.getMethod("getParentWindowLayoutInfo", null);
        Method method6 = SplitAttributesCalculatorParams.class.getMethod("getSplitRuleTag", null);
        if (b2.C(method, yj1.INSTANCE)) {
            if (method.getReturnType().equals(u0.o()) && b2.B(method2) && method2.getReturnType().equals(Configuration.class) && b2.B(method3) && method3.getReturnType().equals(SplitAttributes.class) && b2.B(method4)) {
                Class cls = Boolean.TYPE;
                if (b2.z(cls, method4, cls) && b2.B(method5) && method5.getReturnType().equals(WindowLayoutInfo.class) && b2.B(method6) && method6.getReturnType().equals(String.class)) {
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
