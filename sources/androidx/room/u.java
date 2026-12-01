package androidx.room;

import androidx.arch.core.executor.ArchTaskExecutor;
import defpackage.k2;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class u extends InvalidationTracker.Observer {
    public final /* synthetic */ v b;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public u(String[] strArr, v vVar) {
        super(strArr);
        this.b = vVar;
    }

    @Override // androidx.room.InvalidationTracker.Observer
    public final void onInvalidated(Set set) {
        set.getClass();
        ArchTaskExecutor.getInstance().executeOnMainThread(new k2(this.b, (byte) 23));
    }
}
