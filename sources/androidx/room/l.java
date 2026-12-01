package androidx.room;

import android.content.ComponentName;
import android.content.ServiceConnection;
import android.os.IBinder;
import android.os.RemoteException;
import android.util.Log;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class l implements ServiceConnection {
    public final /* synthetic */ m a;

    public l(m mVar) {
        this.a = mVar;
    }

    @Override // android.content.ServiceConnection
    public final void onServiceConnected(ComponentName componentName, IBinder iBinder) {
        componentName.getClass();
        iBinder.getClass();
        IMultiInstanceInvalidationService iMultiInstanceInvalidationServiceAsInterface = IMultiInstanceInvalidationService.Stub.asInterface(iBinder);
        m mVar = this.a;
        mVar.g = iMultiInstanceInvalidationServiceAsInterface;
        if (iMultiInstanceInvalidationServiceAsInterface != null) {
            try {
                mVar.f = iMultiInstanceInvalidationServiceAsInterface.registerCallback(mVar.j, mVar.a);
            } catch (RemoteException e) {
                Log.w(Room.LOG_TAG, "Cannot register multi-instance invalidation callback", e);
            }
        }
    }

    @Override // android.content.ServiceConnection
    public final void onServiceDisconnected(ComponentName componentName) {
        componentName.getClass();
        this.a.g = null;
    }
}
