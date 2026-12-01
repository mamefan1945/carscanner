package androidx.room;

import android.os.RemoteException;
import android.util.Log;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class k extends InvalidationTracker.Observer {
    public final /* synthetic */ m b;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public k(m mVar, String[] strArr) {
        super(strArr);
        this.b = mVar;
    }

    @Override // androidx.room.InvalidationTracker.Observer
    public final void onInvalidated(Set set) {
        set.getClass();
        m mVar = this.b;
        if (mVar.e.get()) {
            return;
        }
        try {
            IMultiInstanceInvalidationService iMultiInstanceInvalidationService = mVar.g;
            if (iMultiInstanceInvalidationService != null) {
                iMultiInstanceInvalidationService.broadcastInvalidation(mVar.f, (String[]) set.toArray(new String[0]));
            }
        } catch (RemoteException e) {
            Log.w(Room.LOG_TAG, "Cannot broadcast invalidation", e);
        }
    }
}
