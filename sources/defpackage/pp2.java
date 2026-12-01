package defpackage;

import android.content.ComponentName;
import android.content.ServiceConnection;
import android.os.IBinder;
import android.os.IInterface;
import com.android.billingclient.api.e;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class pp2 implements ServiceConnection {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;

    public /* synthetic */ pp2(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    @Override // android.content.ServiceConnection
    public final void onServiceConnected(ComponentName componentName, IBinder iBinder) {
        cq2 tp2Var;
        switch (this.a) {
            case 0:
                up2 up2Var = (up2) this.b;
                up2Var.b.d("ServiceConnectionImpl.onServiceConnected(%s)", componentName);
                up2Var.a().post(new fo2(this, iBinder));
                break;
            default:
                rz2.h("BillingClientTesting", "Billing Override Service connected.");
                e eVar = (e) this.b;
                int i = xp2.b;
                if (iBinder == null) {
                    tp2Var = null;
                } else {
                    IInterface iInterfaceQueryLocalInterface = iBinder.queryLocalInterface("com.google.android.apps.play.billingtestcompanion.aidl.IBillingOverrideService");
                    tp2Var = iInterfaceQueryLocalInterface instanceof cq2 ? (cq2) iInterfaceQueryLocalInterface : new tp2(iBinder, "com.google.android.apps.play.billingtestcompanion.aidl.IBillingOverrideService", (byte) 4);
                }
                eVar.M = tp2Var;
                eVar.L = (byte) 2;
                eVar.R(26);
                break;
        }
    }

    @Override // android.content.ServiceConnection
    public final void onServiceDisconnected(ComponentName componentName) {
        switch (this.a) {
            case 0:
                up2 up2Var = (up2) this.b;
                up2Var.b.d("ServiceConnectionImpl.onServiceDisconnected(%s)", componentName);
                up2Var.a().post(new lo2(this, (byte) 1));
                break;
            default:
                rz2.i("BillingClientTesting", "Billing Override Service disconnected.");
                e eVar = (e) this.b;
                eVar.M = null;
                eVar.L = (byte) 0;
                break;
        }
    }
}
