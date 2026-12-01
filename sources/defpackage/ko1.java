package defpackage;

import android.app.Activity;
import android.graphics.Rect;
import androidx.window.extensions.embedding.EmbeddedActivityWindowInfo;
import java.lang.reflect.Method;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ko1 extends tq0 implements Function0 {
    public static final ko1 INSTANCE = new ko1(0);

    /* JADX WARN: Code duplicated, block: B:19:0x0061  */
    @Override // kotlin.jvm.functions.Function0
    /* JADX INFO: renamed from: b, reason: merged with bridge method [inline-methods] */
    public final Boolean invoke() throws NoSuchMethodException {
        boolean z;
        Method method = EmbeddedActivityWindowInfo.class.getMethod("getActivity", null);
        Method method2 = EmbeddedActivityWindowInfo.class.getMethod("isEmbedded", null);
        Method method3 = EmbeddedActivityWindowInfo.class.getMethod("getTaskBounds", null);
        Method method4 = EmbeddedActivityWindowInfo.class.getMethod("getActivityStackBounds", null);
        if (b2.C(method, yj1.INSTANCE) && method.getReturnType().equals(Activity.class) && b2.B(method2)) {
            Class cls = Boolean.TYPE;
            if (b2.z(cls, method2, cls) && b2.B(method3) && method3.getReturnType().equals(Rect.class) && b2.B(method4) && method4.getReturnType().equals(Rect.class)) {
                z = true;
            } else {
                z = false;
            }
        } else {
            z = false;
        }
        return Boolean.valueOf(z);
    }
}
