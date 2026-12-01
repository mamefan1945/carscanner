package defpackage;

import android.content.Intent;
import androidx.window.extensions.embedding.SplitPlaceholderRule;
import java.lang.reflect.Method;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class vo1 extends tq0 implements Function0 {
    public static final vo1 INSTANCE = new vo1(0);

    /* JADX WARN: Code duplicated, block: B:15:0x0047  */
    @Override // kotlin.jvm.functions.Function0
    /* JADX INFO: renamed from: b, reason: merged with bridge method [inline-methods] */
    public final Boolean invoke() throws NoSuchMethodException {
        boolean z;
        Method method = SplitPlaceholderRule.class.getMethod("getPlaceholderIntent", null);
        Method method2 = SplitPlaceholderRule.class.getMethod("isSticky", null);
        Method method3 = SplitPlaceholderRule.class.getMethod("getFinishPrimaryWithSecondary", null);
        if (b2.C(method, yj1.INSTANCE) && method.getReturnType().equals(Intent.class) && b2.B(method2)) {
            Class cls = Boolean.TYPE;
            if (b2.z(cls, method2, cls) && b2.B(method3)) {
                Class cls2 = Integer.TYPE;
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
