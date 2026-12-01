package com.google.android.gms.maps.model;

import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.RemoteException;
import defpackage.am2;
import defpackage.e03;
import defpackage.fm2;
import defpackage.lm2;
import defpackage.qz2;
import defpackage.ui2;
import defpackage.vg3;
import defpackage.vl2;
import defpackage.xm3;
import java.util.ArrayList;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class IndoorBuilding {
    public final vl2 a;

    public IndoorBuilding(vl2 vl2Var) {
        vg3 vg3Var = vg3.zza;
        e03.h(vl2Var, "delegate");
        this.a = vl2Var;
        e03.h(vg3Var, "shim");
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof IndoorBuilding)) {
            return false;
        }
        try {
            vl2 vl2Var = this.a;
            vl2 vl2Var2 = ((IndoorBuilding) obj).a;
            xm3 xm3Var = (xm3) vl2Var;
            Parcel parcelI1 = xm3Var.i1();
            qz2.d(parcelI1, vl2Var2);
            Parcel parcelH1 = xm3Var.h1(parcelI1, 5);
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public int getActiveLevelIndex() {
        try {
            xm3 xm3Var = (xm3) this.a;
            Parcel parcelH1 = xm3Var.h1(xm3Var.i1(), 1);
            int i = parcelH1.readInt();
            parcelH1.recycle();
            return i;
        } catch (RemoteException e) {
            ui2.g(e);
            return 0;
        }
    }

    public int getDefaultLevelIndex() {
        try {
            xm3 xm3Var = (xm3) this.a;
            Parcel parcelH1 = xm3Var.h1(xm3Var.i1(), 2);
            int i = parcelH1.readInt();
            parcelH1.recycle();
            return i;
        } catch (RemoteException e) {
            ui2.g(e);
            return 0;
        }
    }

    public List<IndoorLevel> getLevels() {
        lm2 am2Var;
        try {
            xm3 xm3Var = (xm3) this.a;
            Parcel parcelH1 = xm3Var.h1(xm3Var.i1(), 3);
            ArrayList<IBinder> arrayListCreateBinderArrayList = parcelH1.createBinderArrayList();
            parcelH1.recycle();
            ArrayList arrayList = new ArrayList(arrayListCreateBinderArrayList.size());
            int size = arrayListCreateBinderArrayList.size();
            int i = 0;
            while (i < size) {
                IBinder iBinder = arrayListCreateBinderArrayList.get(i);
                i++;
                IBinder iBinder2 = iBinder;
                int i2 = fm2.b;
                if (iBinder2 == null) {
                    am2Var = null;
                } else {
                    IInterface iInterfaceQueryLocalInterface = iBinder2.queryLocalInterface("com.google.android.gms.maps.model.internal.IIndoorLevelDelegate");
                    am2Var = iInterfaceQueryLocalInterface instanceof lm2 ? (lm2) iInterfaceQueryLocalInterface : new am2(iBinder2, "com.google.android.gms.maps.model.internal.IIndoorLevelDelegate", (byte) 3);
                }
                arrayList.add(new IndoorLevel(am2Var));
            }
            return arrayList;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public final int hashCode() {
        try {
            xm3 xm3Var = (xm3) this.a;
            Parcel parcelH1 = xm3Var.h1(xm3Var.i1(), 6);
            int i = parcelH1.readInt();
            parcelH1.recycle();
            return i;
        } catch (RemoteException e) {
            ui2.g(e);
            return 0;
        }
    }

    public boolean isUnderground() {
        try {
            xm3 xm3Var = (xm3) this.a;
            Parcel parcelH1 = xm3Var.h1(xm3Var.i1(), 4);
            ClassLoader classLoader = qz2.a;
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }
}
