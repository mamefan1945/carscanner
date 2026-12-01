package com.google.android.gms.maps;

import android.location.Location;
import android.os.Parcel;
import android.os.RemoteException;
import defpackage.qn2;
import defpackage.qz2;
import defpackage.ui2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class n implements LocationSource.OnLocationChangedListener {
    public final /* synthetic */ qn2 a;

    public n(qn2 qn2Var) {
        this.a = qn2Var;
    }

    @Override // com.google.android.gms.maps.LocationSource.OnLocationChangedListener
    public final void onLocationChanged(Location location) {
        try {
            qn2 qn2Var = this.a;
            Parcel parcelI1 = qn2Var.i1();
            qz2.c(parcelI1, location);
            qn2Var.l1(parcelI1, 2);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }
}
