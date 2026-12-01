package com.google.android.gms.maps;

import android.graphics.Point;
import android.os.Parcel;
import android.os.RemoteException;
import com.google.android.gms.dynamic.IObjectWrapper;
import com.google.android.gms.maps.model.LatLng;
import com.google.android.gms.maps.model.VisibleRegion;
import defpackage.ay2;
import defpackage.e03;
import defpackage.m81;
import defpackage.qz2;
import defpackage.ui2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Projection {
    public final ay2 a;

    public Projection(ay2 ay2Var) {
        this.a = ay2Var;
    }

    public LatLng fromScreenLocation(Point point) {
        e03.g(point);
        try {
            ay2 ay2Var = this.a;
            m81 m81Var = new m81(point);
            Parcel parcelI1 = ay2Var.i1();
            qz2.d(parcelI1, m81Var);
            Parcel parcelH1 = ay2Var.h1(parcelI1, 1);
            LatLng latLng = (LatLng) qz2.a(parcelH1, LatLng.CREATOR);
            parcelH1.recycle();
            return latLng;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public VisibleRegion getVisibleRegion() {
        try {
            ay2 ay2Var = this.a;
            Parcel parcelH1 = ay2Var.h1(ay2Var.i1(), 3);
            VisibleRegion visibleRegion = (VisibleRegion) qz2.a(parcelH1, VisibleRegion.CREATOR);
            parcelH1.recycle();
            return visibleRegion;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public Point toScreenLocation(LatLng latLng) {
        e03.g(latLng);
        try {
            ay2 ay2Var = this.a;
            Parcel parcelI1 = ay2Var.i1();
            qz2.c(parcelI1, latLng);
            Parcel parcelH1 = ay2Var.h1(parcelI1, 2);
            IObjectWrapper iObjectWrapperK1 = m81.k1(parcelH1.readStrongBinder());
            parcelH1.recycle();
            return (Point) m81.l1(iObjectWrapperK1);
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }
}
