package androidx.room;

import android.os.CancellationSignal;
import defpackage.dn0;
import defpackage.rx1;
import defpackage.w82;
import java.lang.reflect.InvocationTargetException;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d implements Function1 {
    public final /* synthetic */ CancellationSignal a;
    public final /* synthetic */ rx1 b;

    public d(CancellationSignal cancellationSignal, rx1 rx1Var) {
        this.a = cancellationSignal;
        this.b = rx1Var;
    }

    @Override // kotlin.jvm.functions.Function1
    public final Object invoke(Object obj) throws IllegalAccessException, InvocationTargetException {
        CancellationSignal cancellationSignal = this.a;
        if (cancellationSignal != null) {
            cancellationSignal.cancel();
        }
        int i = dn0.a;
        this.b.c(null);
        return w82.INSTANCE;
    }
}
