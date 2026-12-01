package com.google.android.gms.maps.model;

import android.os.Parcel;
import android.os.RemoteException;
import com.google.android.gms.dynamic.IObjectWrapper;
import defpackage.e03;
import defpackage.ep2;
import defpackage.m81;
import defpackage.mp2;
import defpackage.qf;
import defpackage.qz2;
import defpackage.ui2;
import java.util.ArrayList;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Polyline {
    public final mp2 a;

    public Polyline(mp2 mp2Var) {
        e03.g(mp2Var);
        this.a = mp2Var;
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof Polyline)) {
            return false;
        }
        try {
            mp2 mp2Var = this.a;
            mp2 mp2Var2 = ((Polyline) obj).a;
            ep2 ep2Var = (ep2) mp2Var;
            Parcel parcelI1 = ep2Var.i1();
            qz2.d(parcelI1, mp2Var2);
            Parcel parcelH1 = ep2Var.h1(parcelI1, 15);
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public int getColor() {
        try {
            ep2 ep2Var = (ep2) this.a;
            Parcel parcelH1 = ep2Var.h1(ep2Var.i1(), 8);
            int i = parcelH1.readInt();
            parcelH1.recycle();
            return i;
        } catch (RemoteException e) {
            ui2.g(e);
            return 0;
        }
    }

    public Cap getEndCap() {
        try {
            ep2 ep2Var = (ep2) this.a;
            Parcel parcelH1 = ep2Var.h1(ep2Var.i1(), 22);
            Cap cap = (Cap) qz2.a(parcelH1, Cap.CREATOR);
            parcelH1.recycle();
            return cap.a();
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public String getId() {
        try {
            ep2 ep2Var = (ep2) this.a;
            Parcel parcelH1 = ep2Var.h1(ep2Var.i1(), 2);
            String string = parcelH1.readString();
            parcelH1.recycle();
            return string;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public int getJointType() {
        try {
            ep2 ep2Var = (ep2) this.a;
            Parcel parcelH1 = ep2Var.h1(ep2Var.i1(), 24);
            int i = parcelH1.readInt();
            parcelH1.recycle();
            return i;
        } catch (RemoteException e) {
            ui2.g(e);
            return 0;
        }
    }

    public List<PatternItem> getPattern() {
        try {
            ep2 ep2Var = (ep2) this.a;
            Parcel parcelH1 = ep2Var.h1(ep2Var.i1(), 26);
            ArrayList arrayListCreateTypedArrayList = parcelH1.createTypedArrayList(PatternItem.CREATOR);
            parcelH1.recycle();
            return PatternItem.a(arrayListCreateTypedArrayList);
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public List<LatLng> getPoints() {
        try {
            ep2 ep2Var = (ep2) this.a;
            Parcel parcelH1 = ep2Var.h1(ep2Var.i1(), 4);
            ArrayList arrayListCreateTypedArrayList = parcelH1.createTypedArrayList(LatLng.CREATOR);
            parcelH1.recycle();
            return arrayListCreateTypedArrayList;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public List<StyleSpan> getSpans() {
        try {
            ep2 ep2Var = (ep2) this.a;
            Parcel parcelH1 = ep2Var.h1(ep2Var.i1(), 30);
            ArrayList arrayListCreateTypedArrayList = parcelH1.createTypedArrayList(StyleSpan.CREATOR);
            parcelH1.recycle();
            return arrayListCreateTypedArrayList;
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public Cap getStartCap() {
        try {
            ep2 ep2Var = (ep2) this.a;
            Parcel parcelH1 = ep2Var.h1(ep2Var.i1(), 20);
            Cap cap = (Cap) qz2.a(parcelH1, Cap.CREATOR);
            parcelH1.recycle();
            return cap.a();
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public Object getTag() {
        try {
            ep2 ep2Var = (ep2) this.a;
            Parcel parcelH1 = ep2Var.h1(ep2Var.i1(), 28);
            IObjectWrapper iObjectWrapperK1 = m81.k1(parcelH1.readStrongBinder());
            parcelH1.recycle();
            return m81.l1(iObjectWrapperK1);
        } catch (RemoteException e) {
            ui2.g(e);
            return null;
        }
    }

    public float getWidth() {
        try {
            ep2 ep2Var = (ep2) this.a;
            Parcel parcelH1 = ep2Var.h1(ep2Var.i1(), 6);
            float f = parcelH1.readFloat();
            parcelH1.recycle();
            return f;
        } catch (RemoteException e) {
            ui2.g(e);
            return qf.HUE_RED;
        }
    }

    public float getZIndex() {
        try {
            ep2 ep2Var = (ep2) this.a;
            Parcel parcelH1 = ep2Var.h1(ep2Var.i1(), 10);
            float f = parcelH1.readFloat();
            parcelH1.recycle();
            return f;
        } catch (RemoteException e) {
            ui2.g(e);
            return qf.HUE_RED;
        }
    }

    public final int hashCode() {
        try {
            ep2 ep2Var = (ep2) this.a;
            Parcel parcelH1 = ep2Var.h1(ep2Var.i1(), 16);
            int i = parcelH1.readInt();
            parcelH1.recycle();
            return i;
        } catch (RemoteException e) {
            ui2.g(e);
            return 0;
        }
    }

    public boolean isClickable() {
        try {
            ep2 ep2Var = (ep2) this.a;
            Parcel parcelH1 = ep2Var.h1(ep2Var.i1(), 18);
            ClassLoader classLoader = qz2.a;
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public boolean isGeodesic() {
        try {
            ep2 ep2Var = (ep2) this.a;
            Parcel parcelH1 = ep2Var.h1(ep2Var.i1(), 14);
            ClassLoader classLoader = qz2.a;
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public boolean isVisible() {
        try {
            ep2 ep2Var = (ep2) this.a;
            Parcel parcelH1 = ep2Var.h1(ep2Var.i1(), 12);
            ClassLoader classLoader = qz2.a;
            boolean z = parcelH1.readInt() != 0;
            parcelH1.recycle();
            return z;
        } catch (RemoteException e) {
            ui2.g(e);
            return false;
        }
    }

    public void remove() {
        try {
            ep2 ep2Var = (ep2) this.a;
            ep2Var.l1(ep2Var.i1(), 1);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setClickable(boolean z) {
        try {
            ep2 ep2Var = (ep2) this.a;
            Parcel parcelI1 = ep2Var.i1();
            ClassLoader classLoader = qz2.a;
            parcelI1.writeInt(z ? 1 : 0);
            ep2Var.l1(parcelI1, 17);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setColor(int i) {
        try {
            ep2 ep2Var = (ep2) this.a;
            Parcel parcelI1 = ep2Var.i1();
            parcelI1.writeInt(i);
            ep2Var.l1(parcelI1, 7);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setEndCap(Cap cap) {
        e03.h(cap, "endCap must not be null");
        try {
            ep2 ep2Var = (ep2) this.a;
            Parcel parcelI1 = ep2Var.i1();
            qz2.c(parcelI1, cap);
            ep2Var.l1(parcelI1, 21);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setGeodesic(boolean z) {
        try {
            ep2 ep2Var = (ep2) this.a;
            Parcel parcelI1 = ep2Var.i1();
            ClassLoader classLoader = qz2.a;
            parcelI1.writeInt(z ? 1 : 0);
            ep2Var.l1(parcelI1, 13);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setJointType(int i) {
        try {
            ep2 ep2Var = (ep2) this.a;
            Parcel parcelI1 = ep2Var.i1();
            parcelI1.writeInt(i);
            ep2Var.l1(parcelI1, 23);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setPattern(List<PatternItem> list) {
        try {
            ep2 ep2Var = (ep2) this.a;
            Parcel parcelI1 = ep2Var.i1();
            parcelI1.writeTypedList(list);
            ep2Var.l1(parcelI1, 25);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setPoints(List<LatLng> list) {
        e03.h(list, "points must not be null");
        try {
            ep2 ep2Var = (ep2) this.a;
            Parcel parcelI1 = ep2Var.i1();
            parcelI1.writeTypedList(list);
            ep2Var.l1(parcelI1, 3);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setSpans(List<StyleSpan> list) {
        try {
            ep2 ep2Var = (ep2) this.a;
            Parcel parcelI1 = ep2Var.i1();
            parcelI1.writeTypedList(list);
            ep2Var.l1(parcelI1, 29);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setStartCap(Cap cap) {
        e03.h(cap, "startCap must not be null");
        try {
            ep2 ep2Var = (ep2) this.a;
            Parcel parcelI1 = ep2Var.i1();
            qz2.c(parcelI1, cap);
            ep2Var.l1(parcelI1, 19);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setTag(Object obj) {
        try {
            mp2 mp2Var = this.a;
            m81 m81Var = new m81(obj);
            ep2 ep2Var = (ep2) mp2Var;
            Parcel parcelI1 = ep2Var.i1();
            qz2.d(parcelI1, m81Var);
            ep2Var.l1(parcelI1, 27);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setVisible(boolean z) {
        try {
            ep2 ep2Var = (ep2) this.a;
            Parcel parcelI1 = ep2Var.i1();
            ClassLoader classLoader = qz2.a;
            parcelI1.writeInt(z ? 1 : 0);
            ep2Var.l1(parcelI1, 11);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setWidth(float f) {
        try {
            ep2 ep2Var = (ep2) this.a;
            Parcel parcelI1 = ep2Var.i1();
            parcelI1.writeFloat(f);
            ep2Var.l1(parcelI1, 5);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }

    public void setZIndex(float f) {
        try {
            ep2 ep2Var = (ep2) this.a;
            Parcel parcelI1 = ep2Var.i1();
            parcelI1.writeFloat(f);
            ep2Var.l1(parcelI1, 9);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }
}
