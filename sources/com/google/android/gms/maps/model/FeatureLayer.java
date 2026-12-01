package com.google.android.gms.maps.model;

import android.os.Parcel;
import android.os.RemoteException;
import defpackage.ao2;
import defpackage.e03;
import defpackage.em3;
import defpackage.qz2;
import defpackage.ui2;
import defpackage.yk3;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class FeatureLayer {
    public final em3 a;
    public StyleFactory b;
    public final HashMap c = new HashMap();

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnFeatureClickListener {
        void onFeatureClick(FeatureClickEvent featureClickEvent);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface StyleFactory {
        FeatureStyle getStyle(Feature feature);
    }

    public FeatureLayer(em3 em3Var) {
        e03.g(em3Var);
        this.a = em3Var;
    }

    public final void addOnFeatureClickListener(OnFeatureClickListener onFeatureClickListener) {
        try {
            b bVar = new b(onFeatureClickListener);
            this.c.put(onFeatureClickListener, bVar);
            yk3 yk3Var = (yk3) this.a;
            Parcel parcelI1 = yk3Var.i1();
            qz2.d(parcelI1, bVar);
            yk3Var.l1(parcelI1, 4);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public String getDatasetId() {
        try {
            yk3 yk3Var = (yk3) this.a;
            Parcel parcelH1 = yk3Var.h1(yk3Var.i1(), 6);
            String string = parcelH1.readString();
            parcelH1.recycle();
            return string;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public StyleFactory getFeatureStyle() {
        return this.b;
    }

    public String getFeatureType() {
        try {
            yk3 yk3Var = (yk3) this.a;
            Parcel parcelH1 = yk3Var.h1(yk3Var.i1(), 1);
            String string = parcelH1.readString();
            parcelH1.recycle();
            return string;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public boolean isAvailable() {
        try {
            yk3 yk3Var = (yk3) this.a;
            Parcel parcelH1 = yk3Var.h1(yk3Var.i1(), 2);
            ClassLoader classLoader = qz2.a;
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public final void removeOnFeatureClickListener(OnFeatureClickListener onFeatureClickListener) {
        try {
            HashMap map = this.c;
            if (map.containsKey(onFeatureClickListener)) {
                em3 em3Var = this.a;
                ao2 ao2Var = (ao2) map.get(onFeatureClickListener);
                yk3 yk3Var = (yk3) em3Var;
                Parcel parcelI1 = yk3Var.i1();
                qz2.d(parcelI1, ao2Var);
                yk3Var.l1(parcelI1, 5);
                map.remove(onFeatureClickListener);
            }
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setFeatureStyle(StyleFactory styleFactory) {
        this.b = styleFactory;
        em3 em3Var = this.a;
        if (styleFactory == null) {
            try {
                yk3 yk3Var = (yk3) em3Var;
                Parcel parcelI1 = yk3Var.i1();
                qz2.d(parcelI1, null);
                yk3Var.l1(parcelI1, 3);
                return;
            } catch (RemoteException e) {
                ui2.g(e);
                return;
            }
        }
        try {
            a aVar = new a(styleFactory);
            yk3 yk3Var2 = (yk3) em3Var;
            Parcel parcelI2 = yk3Var2.i1();
            qz2.d(parcelI2, aVar);
            yk3Var2.l1(parcelI2, 3);
        } catch (RemoteException e2) {
            ui2.g(e2);
        }
    }
}
