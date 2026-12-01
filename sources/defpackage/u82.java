package defpackage;

import androidx.work.Logger;
import androidx.work.WorkRequest;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class u82 extends b02 implements if0 {
    public boolean e;
    public /* synthetic */ Throwable f;
    public /* synthetic */ long g;

    @Override // defpackage.je
    public final Object k(Object obj) {
        qt qtVar = qt.COROUTINE_SUSPENDED;
        boolean z = this.e;
        if (!z) {
            d72.y(obj);
            Throwable th = this.f;
            long j = this.g;
            Logger.get().error(v82.a, "Cannot check for unfinished work", th);
            long jMin = Math.min(j * WorkRequest.DEFAULT_BACKOFF_DELAY_MILLIS, v82.b);
            this.e = true;
            if (wx.b(jMin, this) == qtVar) {
                return qtVar;
            }
        } else {
            if (!z) {
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            d72.y(obj);
        }
        return Boolean.TRUE;
    }
}
