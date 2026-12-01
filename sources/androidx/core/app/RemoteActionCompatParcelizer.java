package androidx.core.app;

import android.app.PendingIntent;
import android.os.Parcel;
import android.text.TextUtils;
import androidx.core.graphics.drawable.IconCompat;
import defpackage.ta2;
import defpackage.ua2;
import defpackage.va2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class RemoteActionCompatParcelizer {
    public static RemoteActionCompat read(ta2 ta2Var) {
        RemoteActionCompat remoteActionCompat = new RemoteActionCompat();
        va2 va2VarH = remoteActionCompat.mIcon;
        boolean z = true;
        if (ta2Var.e(1)) {
            va2VarH = ta2Var.h();
        }
        remoteActionCompat.mIcon = (IconCompat) va2VarH;
        CharSequence charSequence = remoteActionCompat.mTitle;
        if (ta2Var.e(2)) {
            charSequence = (CharSequence) TextUtils.CHAR_SEQUENCE_CREATOR.createFromParcel(((ua2) ta2Var).e);
        }
        remoteActionCompat.mTitle = charSequence;
        CharSequence charSequence2 = remoteActionCompat.mContentDescription;
        if (ta2Var.e(3)) {
            charSequence2 = (CharSequence) TextUtils.CHAR_SEQUENCE_CREATOR.createFromParcel(((ua2) ta2Var).e);
        }
        remoteActionCompat.mContentDescription = charSequence2;
        remoteActionCompat.mActionIntent = (PendingIntent) ta2Var.g(remoteActionCompat.mActionIntent, 4);
        boolean z2 = remoteActionCompat.mEnabled;
        if (ta2Var.e(5)) {
            z2 = ((ua2) ta2Var).e.readInt() != 0;
        }
        remoteActionCompat.mEnabled = z2;
        boolean z3 = remoteActionCompat.mShouldShowIcon;
        if (!ta2Var.e(6)) {
            z = z3;
        } else if (((ua2) ta2Var).e.readInt() == 0) {
            z = false;
        }
        remoteActionCompat.mShouldShowIcon = z;
        return remoteActionCompat;
    }

    public static void write(RemoteActionCompat remoteActionCompat, ta2 ta2Var) {
        ta2Var.getClass();
        IconCompat iconCompat = remoteActionCompat.mIcon;
        ta2Var.i(1);
        ta2Var.l(iconCompat);
        CharSequence charSequence = remoteActionCompat.mTitle;
        ta2Var.i(2);
        Parcel parcel = ((ua2) ta2Var).e;
        TextUtils.writeToParcel(charSequence, parcel, 0);
        CharSequence charSequence2 = remoteActionCompat.mContentDescription;
        ta2Var.i(3);
        TextUtils.writeToParcel(charSequence2, parcel, 0);
        ta2Var.k(remoteActionCompat.mActionIntent, 4);
        boolean z = remoteActionCompat.mEnabled;
        ta2Var.i(5);
        parcel.writeInt(z ? 1 : 0);
        boolean z2 = remoteActionCompat.mShouldShowIcon;
        ta2Var.i(6);
        parcel.writeInt(z2 ? 1 : 0);
    }
}
