package androidx.room;

import android.os.CancellationSignal;
import defpackage.ss;
import java.util.concurrent.Callable;
import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c extends ss {
    public RoomDatabase d;
    public CancellationSignal e;
    public Callable f;
    public CoroutineContext g;
    public /* synthetic */ Object h;
    public final /* synthetic */ CoroutinesRoom.Companion i;
    public int j;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public c(CoroutinesRoom.Companion companion, Continuation continuation) {
        super(continuation);
        this.i = companion;
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        this.h = obj;
        this.j |= Integer.MIN_VALUE;
        return this.i.execute(null, false, null, null, this);
    }
}
