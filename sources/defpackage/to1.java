package defpackage;

import androidx.window.extensions.embedding.SplitPlaceholderRule;
import java.lang.reflect.Method;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class to1 extends tq0 implements Function0 {
    public static final to1 INSTANCE = new to1(0);

    @Override // kotlin.jvm.functions.Function0
    /* JADX INFO: renamed from: b, reason: merged with bridge method [inline-methods] */
    public final Boolean invoke() throws NoSuchMethodException {
        Method method = SplitPlaceholderRule.Builder.class.getMethod("setSplitRatio", Float.TYPE);
        Class cls = Integer.TYPE;
        Method method2 = SplitPlaceholderRule.Builder.class.getMethod("setLayoutDirection", cls);
        Method method3 = SplitPlaceholderRule.Builder.class.getMethod("setSticky", Boolean.TYPE);
        Method method4 = SplitPlaceholderRule.Builder.class.getMethod("setFinishPrimaryWithSecondary", cls);
        return Boolean.valueOf(b2.C(method, yj1.INSTANCE) && method.getReturnType().equals(SplitPlaceholderRule.Builder.class) && b2.B(method2) && method2.getReturnType().equals(SplitPlaceholderRule.Builder.class) && b2.B(method3) && method3.getReturnType().equals(SplitPlaceholderRule.Builder.class) && b2.B(method4) && method4.getReturnType().equals(SplitPlaceholderRule.Builder.class));
    }
}
