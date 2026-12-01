package com.google.android.gms.maps.model;

import android.os.Parcel;
import android.os.RemoteException;
import defpackage.dn2;
import defpackage.e03;
import defpackage.qz2;
import defpackage.sm2;
import defpackage.ui2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class MapCapabilities {
    public final dn2 a;

    public MapCapabilities(dn2 dn2Var) {
        e03.g(dn2Var);
        this.a = dn2Var;
    }

    public boolean isAdvancedMarkersAvailable() {
        try {
            sm2 sm2Var = (sm2) this.a;
            boolean z = true;
            Parcel parcelH1 = sm2Var.h1(sm2Var.i1(), 1);
            ClassLoader classLoader = qz2.a;
            if (parcelH1.readInt() == 0) {
                z = false;
            }
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public boolean isDataDrivenStylingAvailable() {
        try {
            sm2 sm2Var = (sm2) this.a;
            Parcel parcelH1 = sm2Var.h1(sm2Var.i1(), 2);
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
