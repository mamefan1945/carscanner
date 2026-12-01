package defpackage;

import android.view.View;
import com.google.android.material.search.SearchView;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class sr1 implements View.OnClickListener {
    public final /* synthetic */ byte a;
    public final /* synthetic */ SearchView b;

    public /* synthetic */ sr1(SearchView searchView, byte b) {
        this.a = b;
        this.b = searchView;
    }

    @Override // android.view.View.OnClickListener
    public final void onClick(View view) {
        byte b = this.a;
        SearchView searchView = this.b;
        switch (b) {
            case 0:
                int i = SearchView.D;
                if (!searchView.B.equals(cs1.HIDDEN) && !searchView.B.equals(cs1.HIDING)) {
                    searchView.o.i();
                    break;
                }
                break;
            case 1:
                int i2 = SearchView.D;
                searchView.j.setText("");
                searchView.e();
                break;
            default:
                int i3 = SearchView.D;
                searchView.f();
                break;
        }
    }
}
