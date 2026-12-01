package defpackage;

import android.os.IBinder;
import androidx.window.extensions.embedding.SplitInfo;
import java.lang.reflect.Method;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class oo1 extends tq0 implements Function0 {
    public static final oo1 INSTANCE = new oo1(0);

    @Override // kotlin.jvm.functions.Function0
    /* JADX INFO: renamed from: b, reason: merged with bridge method [inline-methods] */
    public final Boolean invoke() throws NoSuchMethodException {
        Method method = SplitInfo.Token.class.getMethod("createFromBinder", IBinder.class);
        return Boolean.valueOf(b2.C(method, yj1.INSTANCE) && method.getReturnType().equals(SplitInfo.Token.class));
    }
}
