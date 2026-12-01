package defpackage;

import android.graphics.Rect;
import android.view.View;
import android.widget.FrameLayout;
import android.widget.ImageView;
import androidx.appcompat.widget.SearchView;
import com.google.android.material.badge.BadgeDrawable;
import com.google.android.material.navigation.NavigationBarItemView;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class p41 implements View.OnLayoutChangeListener {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;

    public /* synthetic */ p41(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    @Override // android.view.View.OnLayoutChangeListener
    public final void onLayoutChange(View view, int i, int i2, int i3, int i4, int i5, int i6, int i7, int i8) {
        BadgeDrawable badgeDrawable;
        byte b = this.a;
        Object obj = this.b;
        switch (b) {
            case 0:
                NavigationBarItemView navigationBarItemView = (NavigationBarItemView) obj;
                ImageView imageView = navigationBarItemView.n;
                if (imageView.getVisibility() == 0 && (badgeDrawable = navigationBarItemView.F) != null) {
                    FrameLayout frameLayout = de.USE_COMPAT_PARENT ? (FrameLayout) imageView.getParent() : null;
                    Rect rect = new Rect();
                    imageView.getDrawingRect(rect);
                    badgeDrawable.setBounds(rect);
                    badgeDrawable.updateBadgeCoordinates((View) imageView, frameLayout);
                    break;
                }
                break;
            case 1:
                ((SearchView) obj).adjustDropDownSizeAndPosition();
                break;
            default:
                y32 y32Var = (y32) obj;
                int[] iArr = new int[2];
                view.getLocationOnScreen(iArr);
                y32Var.K = iArr[0];
                view.getWindowVisibleDisplayFrame(y32Var.D);
                break;
        }
    }
}
