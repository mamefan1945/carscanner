package defpackage;

import android.os.Bundle;
import android.os.Parcel;
import android.os.RemoteException;
import android.view.View;
import android.view.ViewGroup;
import com.google.android.gms.dynamic.IObjectWrapper;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class uj2 implements ok2 {
    public final /* synthetic */ Bundle a;
    public final /* synthetic */ pn2 b;

    public uj2(pn2 pn2Var, Bundle bundle) {
        this.a = bundle;
        Objects.requireNonNull(pn2Var);
        this.b = pn2Var;
    }

    @Override // defpackage.ok2
    public final int a() {
        return 1;
    }

    @Override // defpackage.ok2
    public final void b() {
        ao aoVar = this.b.a;
        Bundle bundle = this.a;
        aoVar.getClass();
        try {
            Bundle bundle2 = new Bundle();
            e03.M(bundle, bundle2);
            ug3 ug3Var = (ug3) aoVar.c;
            Parcel parcelI1 = ug3Var.i1();
            qz2.c(parcelI1, bundle2);
            ug3Var.l1(parcelI1, 2);
            e03.M(bundle2, bundle);
            Parcel parcelH1 = ug3Var.h1(ug3Var.i1(), 8);
            IObjectWrapper iObjectWrapperK1 = m81.k1(parcelH1.readStrongBinder());
            parcelH1.recycle();
            aoVar.d = (View) m81.l1(iObjectWrapperK1);
            ViewGroup viewGroup = (ViewGroup) aoVar.b;
            viewGroup.removeAllViews();
            viewGroup.addView((View) aoVar.d);
        } catch (RemoteException e) {
            ui2.g(e);
        }
    }
}
