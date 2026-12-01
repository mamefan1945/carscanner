package defpackage;

import android.app.Activity;
import android.window.OnBackInvokedCallback;
import android.window.OnBackInvokedDispatcher;
import androidx.appcompat.app.e;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class q8 {
    public static OnBackInvokedDispatcher a(Activity activity) {
        return activity.getOnBackInvokedDispatcher();
    }

    public static OnBackInvokedCallback b(Object obj, e eVar) {
        Objects.requireNonNull(eVar);
        p8 p8Var = new p8(eVar, (byte) 0);
        w0.i(obj).registerOnBackInvokedCallback(t10.NANOS_IN_MILLIS, p8Var);
        return p8Var;
    }

    public static void c(Object obj, Object obj2) {
        w0.i(obj).unregisterOnBackInvokedCallback(w0.d(obj2));
    }
}
