package androidx.room;

import defpackage.ss;
import java.util.concurrent.Callable;
import kotlin.coroutines.Continuation;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a extends ss {
    public Callable d;
    public /* synthetic */ Object e;
    public final /* synthetic */ CoroutinesRoom.Companion f;
    public int g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public a(CoroutinesRoom.Companion companion, Continuation continuation) {
        super(continuation);
        this.f = companion;
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        this.e = obj;
        this.g |= Integer.MIN_VALUE;
        return this.f.execute(null, false, null, this);
    }
}
