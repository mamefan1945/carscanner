package defpackage;

import androidx.recyclerview.widget.RecyclerView;
import com.google.android.gms.common.api.internal.zabk;
import com.google.android.material.navigation.NavigationBarItemView;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class af implements Runnable {
    public final /* synthetic */ byte a;
    public int b;
    public final Object c;

    public af(ef efVar) {
        this.a = (byte) 0;
        this.c = efVar;
        this.b = -1;
    }

    @Override // java.lang.Runnable
    public final void run() {
        byte b = this.a;
        Object obj = this.c;
        switch (b) {
            case 0:
                ((ef) obj).h.o(this.b, 4);
                break;
            case 1:
                int i = this.b;
                ml1 ml1Var = ((f72) obj).a;
                if (ml1Var != null) {
                    ml1Var.b(i);
                }
                break;
            case 2:
                ((zw0) obj).i.smoothScrollToPosition(this.b);
                break;
            case 3:
                int i2 = this.b;
                int[] iArr = NavigationBarItemView.G;
                ((NavigationBarItemView) obj).e(i2);
                break;
            case 4:
                ((RecyclerView) obj).smoothScrollToPosition(this.b);
                break;
            default:
                ((zabk) obj).b(this.b);
                break;
        }
    }

    public af(int i, dd2 dd2Var) {
        this.a = (byte) 4;
        this.b = i;
        this.c = dd2Var;
    }

    public /* synthetic */ af(Object obj, int i, byte b) {
        this.a = b;
        this.c = obj;
        this.b = i;
    }
}
