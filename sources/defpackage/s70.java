package defpackage;

import android.view.ViewGroup;
import com.google.android.material.floatingactionbutton.ExtendedFloatingActionButton;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class s70 implements w70 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ ExtendedFloatingActionButton b;

    public /* synthetic */ s70(ExtendedFloatingActionButton extendedFloatingActionButton, byte b) {
        this.a = b;
        this.b = extendedFloatingActionButton;
    }

    @Override // defpackage.w70
    public final int d() {
        byte b = this.a;
        ExtendedFloatingActionButton extendedFloatingActionButton = this.b;
        switch (b) {
            case 0:
                return extendedFloatingActionButton.getCollapsedPadding();
            default:
                return extendedFloatingActionButton.h;
        }
    }

    @Override // defpackage.w70
    public final int g() {
        byte b = this.a;
        ExtendedFloatingActionButton extendedFloatingActionButton = this.b;
        switch (b) {
            case 0:
                return extendedFloatingActionButton.getCollapsedSize();
            default:
                return (extendedFloatingActionButton.getMeasuredWidth() - (extendedFloatingActionButton.getCollapsedPadding() * 2)) + extendedFloatingActionButton.g + extendedFloatingActionButton.h;
        }
    }

    @Override // defpackage.w70
    public final int getHeight() {
        byte b = this.a;
        ExtendedFloatingActionButton extendedFloatingActionButton = this.b;
        switch (b) {
            case 0:
                return extendedFloatingActionButton.getCollapsedSize();
            default:
                return extendedFloatingActionButton.getMeasuredHeight();
        }
    }

    @Override // defpackage.w70
    public final ViewGroup.LayoutParams h() {
        switch (this.a) {
            case 0:
                ExtendedFloatingActionButton extendedFloatingActionButton = this.b;
                return new ViewGroup.LayoutParams(extendedFloatingActionButton.getCollapsedSize(), extendedFloatingActionButton.getCollapsedSize());
            default:
                return new ViewGroup.LayoutParams(-2, -2);
        }
    }

    @Override // defpackage.w70
    public final int j() {
        byte b = this.a;
        ExtendedFloatingActionButton extendedFloatingActionButton = this.b;
        switch (b) {
            case 0:
                return extendedFloatingActionButton.getCollapsedPadding();
            default:
                return extendedFloatingActionButton.g;
        }
    }
}
