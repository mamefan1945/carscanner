package defpackage;

import android.content.ComponentName;
import android.content.ServiceConnection;
import android.os.IBinder;
import android.os.IInterface;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class k73 implements ServiceConnection {
    public final int a;
    public final /* synthetic */ ne b;

    public k73(ne neVar, int i) {
        this.b = neVar;
        this.a = i;
    }

    @Override // android.content.ServiceConnection
    public final void onServiceConnected(ComponentName componentName, IBinder iBinder) {
        ne neVar = this.b;
        if (iBinder == null) {
            neVar.k();
            return;
        }
        synchronized (neVar.l) {
            try {
                IInterface iInterfaceQueryLocalInterface = iBinder.queryLocalInterface("com.google.android.gms.common.internal.IGmsServiceBroker");
                neVar.m = (iInterfaceQueryLocalInterface == null || !(iInterfaceQueryLocalInterface instanceof ul2)) ? new ul2(iBinder) : (ul2) iInterfaceQueryLocalInterface;
            } catch (Throwable th) {
                throw th;
            }
        }
        ne neVar2 = this.b;
        int i = this.a;
        wb3 wb3Var = new wb3(neVar2, 0, null);
        lr2 lr2Var = neVar2.j;
        lr2Var.sendMessage(lr2Var.obtainMessage(7, i, -1, wb3Var));
    }

    @Override // android.content.ServiceConnection
    public final void onServiceDisconnected(ComponentName componentName) {
        ne neVar = this.b;
        synchronized (neVar.l) {
            neVar.m = null;
        }
        ne neVar2 = this.b;
        int i = this.a;
        lr2 lr2Var = neVar2.j;
        lr2Var.sendMessage(lr2Var.obtainMessage(6, i, 1));
    }
}
