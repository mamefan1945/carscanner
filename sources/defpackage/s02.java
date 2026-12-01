package defpackage;

import android.content.Context;
import android.content.res.TypedArray;
import android.graphics.drawable.Drawable;
import android.util.AttributeSet;
import android.view.View;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class s02 extends View {
    public final int customLayout;
    public final Drawable icon;
    public final CharSequence text;

    public s02(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        a32 a32VarE = a32.e(context, attributeSet, di1.TabItem);
        int i = di1.TabItem_android_text;
        TypedArray typedArray = a32VarE.b;
        this.text = typedArray.getText(i);
        this.icon = a32VarE.b(di1.TabItem_android_icon);
        this.customLayout = typedArray.getResourceId(di1.TabItem_android_layout, 0);
        a32VarE.g();
    }
}
