package androidx.core.graphics.drawable;

import android.content.res.ColorStateList;
import android.os.Parcel;
import android.os.Parcelable;
import defpackage.ta2;
import defpackage.ua2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class IconCompatParcelizer {
    public static IconCompat read(ta2 ta2Var) {
        IconCompat iconCompat = new IconCompat();
        iconCompat.mType = ta2Var.f(iconCompat.mType, 1);
        byte[] bArr = iconCompat.mData;
        if (ta2Var.e(2)) {
            Parcel parcel = ((ua2) ta2Var).e;
            int i = parcel.readInt();
            if (i < 0) {
                bArr = null;
            } else {
                byte[] bArr2 = new byte[i];
                parcel.readByteArray(bArr2);
                bArr = bArr2;
            }
        }
        iconCompat.mData = bArr;
        iconCompat.mParcelable = ta2Var.g(iconCompat.mParcelable, 3);
        iconCompat.mInt1 = ta2Var.f(iconCompat.mInt1, 4);
        iconCompat.mInt2 = ta2Var.f(iconCompat.mInt2, 5);
        iconCompat.mTintList = (ColorStateList) ta2Var.g(iconCompat.mTintList, 6);
        String string = iconCompat.mTintModeStr;
        if (ta2Var.e(7)) {
            string = ((ua2) ta2Var).e.readString();
        }
        iconCompat.mTintModeStr = string;
        String string2 = iconCompat.mString1;
        if (ta2Var.e(8)) {
            string2 = ((ua2) ta2Var).e.readString();
        }
        iconCompat.mString1 = string2;
        iconCompat.onPostParceling();
        return iconCompat;
    }

    public static void write(IconCompat iconCompat, ta2 ta2Var) {
        ta2Var.getClass();
        iconCompat.onPreParceling(false);
        int i = iconCompat.mType;
        if (-1 != i) {
            ta2Var.j(i, 1);
        }
        byte[] bArr = iconCompat.mData;
        if (bArr != null) {
            ta2Var.i(2);
            Parcel parcel = ((ua2) ta2Var).e;
            parcel.writeInt(bArr.length);
            parcel.writeByteArray(bArr);
        }
        Parcelable parcelable = iconCompat.mParcelable;
        if (parcelable != null) {
            ta2Var.k(parcelable, 3);
        }
        int i2 = iconCompat.mInt1;
        if (i2 != 0) {
            ta2Var.j(i2, 4);
        }
        int i3 = iconCompat.mInt2;
        if (i3 != 0) {
            ta2Var.j(i3, 5);
        }
        ColorStateList colorStateList = iconCompat.mTintList;
        if (colorStateList != null) {
            ta2Var.k(colorStateList, 6);
        }
        String str = iconCompat.mTintModeStr;
        if (str != null) {
            ta2Var.i(7);
            ((ua2) ta2Var).e.writeString(str);
        }
        String str2 = iconCompat.mString1;
        if (str2 != null) {
            ta2Var.i(8);
            ((ua2) ta2Var).e.writeString(str2);
        }
    }
}
