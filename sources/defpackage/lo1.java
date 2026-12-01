package defpackage;

import androidx.window.embedding.EmbeddingRule;
import java.lang.reflect.Method;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class lo1 extends tq0 implements Function0 {
    public static final lo1 INSTANCE = new lo1(0);

    @Override // kotlin.jvm.functions.Function0
    public final Object invoke() throws NoSuchMethodException {
        Method method = EmbeddingRule.class.getMethod("getTag", null);
        return Boolean.valueOf(b2.C(method, yj1.INSTANCE) && method.getReturnType().equals(String.class));
    }
}
