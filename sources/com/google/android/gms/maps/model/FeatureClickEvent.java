package com.google.android.gms.maps.model;

import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.RemoteException;
import defpackage.aj3;
import defpackage.e03;
import defpackage.ek3;
import defpackage.oi3;
import defpackage.oj3;
import defpackage.qz2;
import defpackage.ui2;
import java.util.ArrayList;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class FeatureClickEvent {
    public final oi3 a;

    public FeatureClickEvent(oi3 oi3Var) {
        e03.g(oi3Var);
        this.a = oi3Var;
    }

    public List<Feature> getFeatures() {
        ek3 aj3Var;
        try {
            oi3 oi3Var = this.a;
            Parcel parcelH1 = oi3Var.h1(oi3Var.i1(), 2);
            ArrayList<IBinder> arrayListCreateBinderArrayList = parcelH1.createBinderArrayList();
            parcelH1.recycle();
            ArrayList arrayList = new ArrayList(arrayListCreateBinderArrayList.size());
            int size = arrayListCreateBinderArrayList.size();
            int i = 0;
            while (i < size) {
                IBinder iBinder = arrayListCreateBinderArrayList.get(i);
                i++;
                IBinder iBinder2 = iBinder;
                int i2 = oj3.b;
                if (iBinder2 == null) {
                    aj3Var = null;
                } else {
                    IInterface iInterfaceQueryLocalInterface = iBinder2.queryLocalInterface("com.google.android.gms.maps.model.internal.IFeatureDelegate");
                    aj3Var = iInterfaceQueryLocalInterface instanceof ek3 ? (ek3) iInterfaceQueryLocalInterface : new aj3(iBinder2);
                }
                Feature featureA = Feature.a(aj3Var);
                if (featureA != null) {
                    arrayList.add(featureA);
                }
            }
            return arrayList;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public LatLng getLatLng() {
        try {
            oi3 oi3Var = this.a;
            Parcel parcelH1 = oi3Var.h1(oi3Var.i1(), 1);
            LatLng latLng = (LatLng) qz2.a(parcelH1, LatLng.CREATOR);
            parcelH1.recycle();
            return latLng;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }
}
