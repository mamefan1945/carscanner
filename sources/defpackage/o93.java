package defpackage;

import android.os.Parcel;
import com.google.android.gms.ads.initialization.OnInitializationCompleteListener;
import java.util.ArrayList;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class o93 extends rq2 implements zu2 {
    public final /* synthetic */ s93 a;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public o93(s93 s93Var) {
        super("com.google.android.gms.ads.internal.initialization.IInitializationCallback");
        this.a = s93Var;
    }

    @Override // defpackage.zu2
    public final void B0(List list) {
        int i;
        ArrayList arrayList;
        synchronized (this.a.a) {
            s93 s93Var = this.a;
            s93Var.d = false;
            s93Var.e = true;
            arrayList = new ArrayList(this.a.c);
            this.a.c.clear();
        }
        mg0 mg0VarA = s93.a(list);
        int size = arrayList.size();
        for (i = 0; i < size; i++) {
            ((OnInitializationCompleteListener) arrayList.get(i)).onInitializationComplete(mg0VarA);
        }
    }

    @Override // defpackage.rq2
    public final boolean g1(int i, Parcel parcel, Parcel parcel2) {
        if (i != 1) {
            return false;
        }
        ArrayList arrayListCreateTypedArrayList = parcel.createTypedArrayList(xu2.CREATOR);
        sq2.b(parcel);
        B0(arrayListCreateTypedArrayList);
        parcel2.writeNoException();
        return true;
    }
}
