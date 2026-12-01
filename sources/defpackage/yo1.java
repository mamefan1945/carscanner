package defpackage;

import androidx.window.extensions.embedding.SplitAttributes;
import androidx.window.extensions.embedding.SplitRule;
import java.lang.reflect.Method;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class yo1 extends tq0 implements Function0 {
    public static final yo1 INSTANCE = new yo1(0);

    @Override // kotlin.jvm.functions.Function0
    /* JADX INFO: renamed from: b, reason: merged with bridge method [inline-methods] */
    public final Boolean invoke() throws NoSuchMethodException {
        Method method = SplitRule.class.getMethod("getDefaultSplitAttributes", null);
        return Boolean.valueOf(b2.C(method, yj1.INSTANCE) && method.getReturnType().equals(SplitAttributes.class));
    }
}
