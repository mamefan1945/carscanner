package androidx.car.app.model;

import defpackage.my1;
import defpackage.wj;
import defpackage.yj;
import defpackage.zj;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@yj
public final class GridItem implements Item {
    public static final int IMAGE_TYPE_ICON = 1;
    public static final int IMAGE_TYPE_LARGE = 2;
    private final Badge mBadge;
    private final CarIcon mImage;
    private final int mImageType;
    private final boolean mIndexable;
    private final boolean mIsLoading;
    private final OnClickDelegate mOnClickDelegate;
    private final CarText mText;
    private final CarText mTitle;

    public GridItem(Builder builder) {
        this.mIsLoading = builder.f;
        this.mTitle = builder.a;
        this.mText = builder.b;
        this.mImage = builder.c;
        this.mImageType = builder.d;
        this.mOnClickDelegate = builder.e;
        this.mBadge = builder.g;
        this.mIndexable = builder.h;
    }

    public boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof GridItem)) {
            return false;
        }
        GridItem gridItem = (GridItem) obj;
        if (this.mIsLoading == gridItem.mIsLoading && Objects.equals(this.mTitle, gridItem.mTitle) && Objects.equals(this.mText, gridItem.mText) && Objects.equals(this.mImage, gridItem.mImage)) {
            if (Boolean.valueOf(this.mOnClickDelegate == null).equals(Boolean.valueOf(gridItem.mOnClickDelegate == null)) && Objects.equals(this.mBadge, gridItem.mBadge) && this.mImageType == gridItem.mImageType && this.mIndexable == gridItem.mIndexable) {
                return true;
            }
        }
        return false;
    }

    public Badge getBadge() {
        return this.mBadge;
    }

    public CarIcon getImage() {
        return this.mImage;
    }

    public int getImageType() {
        return this.mImageType;
    }

    public OnClickDelegate getOnClickDelegate() {
        return this.mOnClickDelegate;
    }

    public CarText getText() {
        return this.mText;
    }

    public CarText getTitle() {
        return this.mTitle;
    }

    public int hashCode() {
        return Objects.hash(Boolean.valueOf(this.mIsLoading), this.mTitle, this.mImage, Integer.valueOf(this.mImageType), Boolean.valueOf(this.mOnClickDelegate == null), this.mBadge, Boolean.valueOf(this.mIndexable));
    }

    public boolean isIndexable() {
        return this.mIndexable;
    }

    public boolean isLoading() {
        return this.mIsLoading;
    }

    public String toString() {
        return "[title: " + CarText.toShortString(this.mTitle) + ", text: " + CarText.toShortString(this.mText) + ", image: " + this.mImage + ", isLoading: " + this.mIsLoading + ", badge: " + this.mBadge + "]";
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public CarText a;
        public CarText b;
        public CarIcon c;
        public OnClickDelegate e;
        public boolean f;
        public Badge g;
        public int d = 2;
        public boolean h = true;

        public GridItem build() {
            boolean z = this.f;
            CarIcon carIcon = this.c;
            if (z == (carIcon != null)) {
                my1.k("When a grid item is loading, the image must not be set and vice versa");
                return null;
            }
            if (z && this.e != null) {
                my1.k("The click listener must not be set on the grid item when it is loading");
                return null;
            }
            if (carIcon != null || this.g == null) {
                return new GridItem(this);
            }
            my1.k("A badge can only be set when a grid item image is also provided");
            return null;
        }

        public Builder setImage(CarIcon carIcon, Badge badge) {
            Objects.requireNonNull(badge);
            this.g = badge;
            Objects.requireNonNull(carIcon);
            return setImage(carIcon);
        }

        public Builder setIndexable(boolean z) {
            this.h = z;
            return this;
        }

        public Builder setLoading(boolean z) {
            this.f = z;
            return this;
        }

        public Builder setOnClickListener(OnClickListener onClickListener) {
            this.e = OnClickDelegateImpl.create(onClickListener);
            return this;
        }

        public Builder setText(CharSequence charSequence) {
            Objects.requireNonNull(charSequence);
            CarText carTextCreate = CarText.create(charSequence);
            this.b = carTextCreate;
            zj.TEXT_WITH_COLORS_AND_ICON.b(carTextCreate);
            return this;
        }

        public Builder setTitle(CharSequence charSequence) {
            if (charSequence == null) {
                this.a = null;
                return this;
            }
            CarText carTextCreate = CarText.create(charSequence);
            zj.TEXT_AND_ICON.b(carTextCreate);
            this.a = carTextCreate;
            return this;
        }

        public Builder setImage(CarIcon carIcon) {
            Objects.requireNonNull(carIcon);
            return setImage(carIcon, 2);
        }

        public Builder setImage(CarIcon carIcon, int i, Badge badge) {
            Objects.requireNonNull(badge);
            this.g = badge;
            Objects.requireNonNull(carIcon);
            return setImage(carIcon, i);
        }

        public Builder setImage(CarIcon carIcon, int i) {
            wj wjVar = wj.UNCONSTRAINED;
            Objects.requireNonNull(carIcon);
            wjVar.b(carIcon);
            this.c = carIcon;
            this.d = i;
            return this;
        }

        public Builder setText(CarText carText) {
            Objects.requireNonNull(carText);
            this.b = carText;
            zj.TEXT_WITH_COLORS_AND_ICON.b(carText);
            return this;
        }

        public Builder setTitle(CarText carText) {
            if (carText == null) {
                this.a = null;
                return this;
            }
            zj.TEXT_AND_ICON.b(carText);
            this.a = carText;
            return this;
        }
    }

    private GridItem() {
        this.mIsLoading = false;
        this.mTitle = null;
        this.mText = null;
        this.mImage = null;
        this.mImageType = 2;
        this.mOnClickDelegate = null;
        this.mBadge = null;
        this.mIndexable = true;
    }
}
