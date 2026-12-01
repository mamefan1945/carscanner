package defpackage;

import androidx.window.extensions.embedding.SplitAttributes;
import java.lang.reflect.Method;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class no1 extends tq0 implements Function0 {
    public static final no1 INSTANCE = new no1(0);

    @Override // kotlin.jvm.functions.Function0
    /* JADX INFO: renamed from: b, reason: merged with bridge method [inline-methods] */
    public final Boolean invoke() throws NoSuchMethodException {
        Method method = SplitAttributes.class.getMethod("getLayoutDirection", null);
        Method method2 = SplitAttributes.class.getMethod("getSplitType", null);
        Method method3 = SplitAttributes.Builder.class.getMethod("setSplitType", SplitAttributes.SplitType.class);
        Class cls = Integer.TYPE;
        return Boolean.valueOf(b2.C(method, yj1.INSTANCE) && b2.z(cls, method, cls) && b2.B(method2) && method2.getReturnType().equals(SplitAttributes.SplitType.class) && b2.B(method3) && b2.B(SplitAttributes.Builder.class.getMethod("setLayoutDirection", cls)));
    }
}
