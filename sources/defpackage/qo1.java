package defpackage;

import androidx.window.extensions.embedding.SplitPairRule;
import java.lang.reflect.Method;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class qo1 extends tq0 implements Function0 {
    public static final qo1 INSTANCE = new qo1(0);

    @Override // kotlin.jvm.functions.Function0
    /* JADX INFO: renamed from: b, reason: merged with bridge method [inline-methods] */
    public final Boolean invoke() throws NoSuchMethodException {
        Method method = SplitPairRule.Builder.class.getMethod("setSplitRatio", Float.TYPE);
        Method method2 = SplitPairRule.Builder.class.getMethod("setLayoutDirection", Integer.TYPE);
        return Boolean.valueOf(b2.C(method, yj1.INSTANCE) && method.getReturnType().equals(SplitPairRule.Builder.class) && b2.B(method2) && method2.getReturnType().equals(SplitPairRule.Builder.class));
    }
}
