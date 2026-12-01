package defpackage;

import androidx.window.extensions.embedding.SplitAttributes;
import androidx.window.extensions.embedding.WindowAttributes;
import java.lang.reflect.Method;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class xo1 extends tq0 implements Function0 {
    public static final xo1 INSTANCE = new xo1(0);

    /* JADX WARN: Code duplicated, block: B:15:0x0050  */
    @Override // kotlin.jvm.functions.Function0
    /* JADX INFO: renamed from: b, reason: merged with bridge method [inline-methods] */
    public final Boolean invoke() throws NoSuchMethodException {
        boolean z;
        Method method = WindowAttributes.class.getMethod("getDimAreaBehavior", null);
        Method method2 = SplitAttributes.class.getMethod("getWindowAttributes", null);
        Method method3 = SplitAttributes.Builder.class.getMethod("setWindowAttributes", WindowAttributes.class);
        if (b2.C(method, yj1.INSTANCE)) {
            Class cls = Integer.TYPE;
            z = b2.z(cls, method, cls) && b2.B(method2) && method2.getReturnType().equals(WindowAttributes.class) && b2.B(method3) && method3.getReturnType().equals(SplitAttributes.Builder.class);
        }
        return Boolean.valueOf(z);
    }
}
