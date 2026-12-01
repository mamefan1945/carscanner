package defpackage;

import android.os.Build;
import android.os.Parcel;
import android.os.Parcelable;
import androidx.recyclerview.widget.t0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class e implements Parcelable.ClassLoaderCreator {
    public final /* synthetic */ byte a;

    public /* synthetic */ e(byte b) {
        this.a = b;
    }

    @Override // android.os.Parcelable.Creator
    public final Object createFromParcel(Parcel parcel) {
        switch (this.a) {
            case 0:
                if (parcel.readParcelable(null) == null) {
                    return f.EMPTY_STATE;
                }
                my1.k("superState must be null");
                return null;
            case 1:
                return new lg(parcel, null);
            case 2:
                return new qg(parcel, (ClassLoader) null);
            case 3:
                return new wl(parcel, null);
            case 4:
                return new xs(parcel, null);
            case 5:
                return new a10(parcel, null);
            case 6:
                return new r70(parcel, null);
            case 7:
                return new nw0(parcel, null);
            case 8:
                return new u41(parcel, null);
            case 9:
                return new x51(parcel, null);
            case 10:
                return new da1(parcel, null);
            case 11:
                return new t0(parcel, null);
            case 12:
                return new or1(parcel, null);
            case 13:
                return new as1(parcel, null);
            case 14:
                return new bs1(parcel, null);
            case 15:
                return new tu1(parcel, (ClassLoader) null);
            case 16:
                return new ew1(parcel);
            case 17:
                return new t12(parcel, null);
            case 18:
                return new o32(parcel, null);
            case 19:
                return new sc2(parcel, null);
            default:
                if (Build.VERSION.SDK_INT >= 24) {
                    return new ed2(parcel, null);
                }
                ed2 ed2Var = new ed2(parcel);
                ed2Var.a = parcel.readInt();
                ed2Var.b = parcel.readInt();
                ed2Var.c = parcel.readParcelable(null);
                return ed2Var;
        }
    }

    @Override // android.os.Parcelable.Creator
    public final Object[] newArray(int i) {
        switch (this.a) {
            case 0:
                return new f[i];
            case 1:
                return new lg[i];
            case 2:
                return new qg[i];
            case 3:
                return new wl[i];
            case 4:
                return new xs[i];
            case 5:
                return new a10[i];
            case 6:
                return new r70[i];
            case 7:
                return new nw0[i];
            case 8:
                return new u41[i];
            case 9:
                return new x51[i];
            case 10:
                return new da1[i];
            case 11:
                return new t0[i];
            case 12:
                return new or1[i];
            case 13:
                return new as1[i];
            case 14:
                return new bs1[i];
            case 15:
                return new tu1[i];
            case 16:
                return new ew1[i];
            case 17:
                return new t12[i];
            case 18:
                return new o32[i];
            case 19:
                return new sc2[i];
            default:
                return new ed2[i];
        }
    }

    @Override // android.os.Parcelable.ClassLoaderCreator
    public final Object createFromParcel(Parcel parcel, ClassLoader classLoader) {
        switch (this.a) {
            case 0:
                if (parcel.readParcelable(classLoader) == null) {
                    return f.EMPTY_STATE;
                }
                my1.k("superState must be null");
                return null;
            case 1:
                return new lg(parcel, classLoader);
            case 2:
                return new qg(parcel, classLoader);
            case 3:
                return new wl(parcel, classLoader);
            case 4:
                return new xs(parcel, classLoader);
            case 5:
                return new a10(parcel, classLoader);
            case 6:
                return new r70(parcel, classLoader);
            case 7:
                return new nw0(parcel, classLoader);
            case 8:
                return new u41(parcel, classLoader);
            case 9:
                return new x51(parcel, classLoader);
            case 10:
                return new da1(parcel, classLoader);
            case 11:
                return new t0(parcel, classLoader);
            case 12:
                return new or1(parcel, classLoader);
            case 13:
                return new as1(parcel, classLoader);
            case 14:
                return new bs1(parcel, classLoader);
            case 15:
                return new tu1(parcel, classLoader);
            case 16:
                return new ew1(parcel);
            case 17:
                return new t12(parcel, classLoader);
            case 18:
                return new o32(parcel, classLoader);
            case 19:
                return new sc2(parcel, classLoader);
            default:
                if (Build.VERSION.SDK_INT >= 24) {
                    return new ed2(parcel, classLoader);
                }
                ed2 ed2Var = new ed2(parcel);
                ed2Var.a = parcel.readInt();
                ed2Var.b = parcel.readInt();
                ed2Var.c = parcel.readParcelable(null);
                return ed2Var;
        }
    }
}
