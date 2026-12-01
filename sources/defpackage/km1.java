package defpackage;

import androidx.room.RoomDatabase;
import kotlin.coroutines.e;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class km1 implements Runnable {
    public final /* synthetic */ gj a;
    public final /* synthetic */ RoomDatabase b;
    public final /* synthetic */ lm1 c;

    public km1(gj gjVar, RoomDatabase roomDatabase, lm1 lm1Var) {
        this.a = gjVar;
        this.b = roomDatabase;
        this.c = lm1Var;
    }

    @Override // java.lang.Runnable
    public final void run() {
        gj gjVar = this.a;
        try {
            ph.a(gjVar.b.minusKey(e.Key), new jm1(this.b, gjVar, this.c, null));
        } catch (Throwable th) {
            gjVar.q(th);
        }
    }
}
