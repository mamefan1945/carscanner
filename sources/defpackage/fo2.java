package defpackage;

import android.os.Bundle;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.RemoteException;
import com.google.android.play.core.tasks.zzi;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class fo2 extends gn2 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;
    public final /* synthetic */ Object c;

    public fo2(pp2 pp2Var, IBinder iBinder) {
        this.a = (byte) 2;
        this.c = pp2Var;
        this.b = iBinder;
    }

    /* JADX WARN: Multi-variable type inference failed */
    @Override // defpackage.gn2
    public final void zza() {
        byte b = this.a;
        Object obj = this.b;
        Object obj2 = this.c;
        byte b2 = 1;
        byte b3 = 0;
        int i = 0;
        switch (b) {
            case 0:
                kq2 kq2Var = (kq2) obj2;
                try {
                    zl3 zl3Var = (zl3) kq2Var.e.n;
                    String str = kq2Var.a;
                    Bundle bundleH = kq2.h();
                    bp2 bp2Var = new bp2(kq2Var, (zzi) obj, b2);
                    vk3 vk3Var = (vk3) zl3Var;
                    Parcel parcelI1 = vk3Var.i1();
                    parcelI1.writeString(str);
                    int i2 = kh3.a;
                    parcelI1.writeInt(1);
                    bundleH.writeToParcel(parcelI1, 0);
                    parcelI1.writeStrongBinder(bp2Var);
                    vk3Var.k1(parcelI1, 10);
                } catch (RemoteException e) {
                    kq2.g.c(e, "keepAlive", new Object[0]);
                    return;
                }
                break;
            case 1:
                up2 up2Var = (up2) obj2;
                gn2 gn2Var = (gn2) obj;
                IInterface iInterface = up2Var.n;
                zm2 zm2Var = up2Var.b;
                ArrayList arrayList = up2Var.d;
                if (iInterface == null && !up2Var.g) {
                    zm2Var.d("Initiate binding to the service.", new Object[0]);
                    arrayList.add(gn2Var);
                    pp2 pp2Var = new pp2(up2Var, b3);
                    up2Var.m = pp2Var;
                    up2Var.g = true;
                    if (!up2Var.a.bindService(up2Var.h, pp2Var, 1)) {
                        zm2Var.d("Failed to bind to the service.", new Object[0]);
                        up2Var.g = false;
                        int size = arrayList.size();
                        while (b3 < size) {
                            ((gn2) arrayList.get(b3)).zzc(new tp("Failed to bind to the service."));
                            b3++;
                        }
                        arrayList.clear();
                    }
                } else if (!up2Var.g) {
                    gn2Var.run();
                } else {
                    zm2Var.d("Waiting to bind to the service.", new Object[0]);
                    arrayList.add(gn2Var);
                }
                break;
            default:
                up2 up2Var2 = (up2) ((pp2) obj2).b;
                up2Var2.n = (IInterface) up2Var2.i.zza((IBinder) obj);
                up2Var2.b.d("linkToDeath", new Object[0]);
                try {
                    up2Var2.n.asBinder().linkToDeath(up2Var2.k, 0);
                } catch (RemoteException e2) {
                    up2Var2.b.c(e2, "linkToDeath failed", new Object[0]);
                }
                up2Var2.g = false;
                ArrayList arrayList2 = up2Var2.d;
                int size2 = arrayList2.size();
                while (i < size2) {
                    Object obj3 = arrayList2.get(i);
                    i++;
                    ((Runnable) obj3).run();
                }
                up2Var2.d.clear();
                break;
        }
    }

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ fo2(Object obj, zzi zziVar, Object obj2, byte b) {
        super(zziVar);
        this.a = b;
        this.c = obj;
        this.b = obj2;
    }
}
