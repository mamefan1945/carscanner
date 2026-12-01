package defpackage;

import androidx.fragment.app.Fragment;
import androidx.fragment.app.FragmentManager;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class bd0 implements ad0 {
    public final String a;
    public final int b;
    public final int c;
    public final /* synthetic */ FragmentManager d;

    public bd0(FragmentManager fragmentManager, String str, int i, int i2) {
        this.d = fragmentManager;
        this.a = str;
        this.b = i;
        this.c = i2;
    }

    @Override // defpackage.ad0
    public final boolean a(ArrayList arrayList, ArrayList arrayList2) {
        FragmentManager fragmentManager = this.d;
        Fragment fragment = fragmentManager.A;
        if (fragment != null && this.b < 0 && this.a == null && fragment.getChildFragmentManager().popBackStackImmediate()) {
            return false;
        }
        return fragmentManager.N(arrayList, arrayList2, this.a, this.b, this.c);
    }
}
