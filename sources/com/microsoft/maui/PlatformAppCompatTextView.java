package com.microsoft.maui;

import android.content.Context;
import android.widget.TextView;
import androidx.appcompat.widget.AppCompatTextView;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class PlatformAppCompatTextView extends AppCompatTextView {
    private boolean isFormatted;

    public PlatformAppCompatTextView(Context context) {
        super(context);
    }

    @Override // androidx.appcompat.widget.AppCompatTextView, android.widget.TextView, android.view.View
    public void onLayout(boolean z, int i, int i2, int i3, int i4) {
        super.onLayout(z, i, i2, i3, i4);
        if (this.isFormatted) {
            onLayoutFormatted(z, i, i2, i3, i4);
        }
    }

    @Override // android.widget.TextView
    public void setText(CharSequence charSequence, TextView.BufferType bufferType) {
        this.isFormatted = !(charSequence instanceof String);
        super.setText(charSequence, bufferType);
    }

    public void onLayoutFormatted(boolean z, int i, int i2, int i3, int i4) {
    }
}
