package defpackage;

import androidx.fragment.app.FragmentManager;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class wc0 implements ad0 {
    public final /* synthetic */ byte a;
    public final String b;
    public final /* synthetic */ FragmentManager c;

    public /* synthetic */ wc0(FragmentManager fragmentManager, String str, byte b) {
        this.a = b;
        this.c = fragmentManager;
        this.b = str;
    }

    @Override // defpackage.ad0
    public final boolean a(ArrayList arrayList, ArrayList arrayList2) {
        switch (this.a) {
            case 0:
                FragmentManager fragmentManager = this.c;
                String str = this.b;
                if (fragmentManager.Q(arrayList, arrayList2, str)) {
                    return fragmentManager.N(arrayList, arrayList2, str, -1, 1);
                }
                return false;
            default:
                return this.c.Q(arrayList, arrayList2, this.b);
        }
    }
}
