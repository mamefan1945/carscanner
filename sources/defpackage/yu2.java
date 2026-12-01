package defpackage;

import android.os.Parcel;
import java.util.Collections;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class yu2 extends bj2 implements zu2 {
    @Override // defpackage.zu2
    public final void B0(List list) {
        List list2 = Collections.EMPTY_LIST;
        Parcel parcelI1 = i1();
        parcelI1.writeTypedList(list2);
        n1(parcelI1, 1);
    }
}
