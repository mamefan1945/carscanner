package androidx.car.app.model;

import defpackage.a2;
import defpackage.d2;
import defpackage.jj1;
import defpackage.my1;
import defpackage.to;
import defpackage.yj;
import defpackage.zj;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Iterator;
import java.util.List;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@yj
public final class GridTemplate implements Template {
    public static final int ITEM_IMAGE_SHAPE_CIRCLE = 2;
    public static final int ITEM_IMAGE_SHAPE_UNSET = 1;
    public static final int ITEM_SIZE_LARGE = 4;
    public static final int ITEM_SIZE_MEDIUM = 2;
    public static final int ITEM_SIZE_SMALL = 1;

    @Deprecated
    private final ActionStrip mActionStrip;
    private final List<Action> mActions;
    private final Header mHeader;

    @Deprecated
    private final Action mHeaderAction;
    private final boolean mIsLoading;
    private final int mItemImageShape;
    private final int mItemSize;
    private final ItemList mSingleList;

    @Deprecated
    private final CarText mTitle;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public boolean a;
        public ItemList b;
        public CarText c;
        public Action d;
        public ActionStrip e;
        public final ArrayList f = new ArrayList();
        public int g = 1;
        public int h = 1;
        public Header i;

        public Builder addAction(Action action) {
            ArrayList arrayList = this.f;
            ArrayList arrayList2 = new ArrayList(arrayList);
            Objects.requireNonNull(action);
            arrayList2.add(action);
            d2.ACTIONS_CONSTRAINTS_FAB.a(arrayList2);
            arrayList.add(action);
            return this;
        }

        public GridTemplate build() {
            ItemList itemList = this.b;
            if (this.a == (itemList != null)) {
                my1.k("Template is in a loading state but lists are added, or vice versa");
                return null;
            }
            if (itemList != null) {
                Iterator<Item> it = itemList.getItems().iterator();
                while (it.hasNext()) {
                    if (!(it.next() instanceof GridItem)) {
                        jj1.h("All the items in grid template's item list must be grid items");
                        return null;
                    }
                }
            }
            return new GridTemplate(this);
        }

        @Deprecated
        public Builder setActionStrip(ActionStrip actionStrip) {
            d2 d2Var = d2.ACTIONS_CONSTRAINTS_SIMPLE;
            Objects.requireNonNull(actionStrip);
            d2Var.a(actionStrip.getActions());
            this.e = actionStrip;
            return this;
        }

        public Builder setHeader(Header header) {
            if (header.getStartHeaderAction() != null) {
                this.d = header.getStartHeaderAction();
            }
            if (header.getTitle() != null) {
                this.c = header.getTitle();
            }
            if (!header.getEndHeaderActions().isEmpty()) {
                a2 a2Var = new a2();
                Iterator<Action> it = header.getEndHeaderActions().iterator();
                while (it.hasNext()) {
                    a2Var.a(it.next());
                }
                this.e = a2Var.b();
            }
            this.i = header;
            return this;
        }

        @Deprecated
        public Builder setHeaderAction(Action action) {
            d2.ACTIONS_CONSTRAINTS_HEADER.a(Collections.singletonList(action));
            this.d = action;
            return this;
        }

        public Builder setItemImageShape(int i) {
            this.h = i;
            return this;
        }

        public Builder setItemSize(int i) {
            this.g = i;
            return this;
        }

        public Builder setLoading(boolean z) {
            this.a = z;
            return this;
        }

        public Builder setSingleList(ItemList itemList) {
            Objects.requireNonNull(itemList);
            this.b = itemList;
            return this;
        }

        @Deprecated
        public Builder setTitle(CharSequence charSequence) {
            Objects.requireNonNull(charSequence);
            CarText carTextCreate = CarText.create(charSequence);
            this.c = carTextCreate;
            zj.TEXT_ONLY.b(carTextCreate);
            return this;
        }
    }

    public GridTemplate(Builder builder) {
        this.mIsLoading = builder.a;
        this.mTitle = builder.c;
        this.mHeaderAction = builder.d;
        this.mSingleList = builder.b;
        this.mActionStrip = builder.e;
        this.mActions = to.a(builder.f);
        this.mItemSize = builder.g;
        this.mItemImageShape = builder.h;
        this.mHeader = builder.i;
    }

    public boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof GridTemplate)) {
            return false;
        }
        GridTemplate gridTemplate = (GridTemplate) obj;
        return this.mIsLoading == gridTemplate.mIsLoading && Objects.equals(this.mTitle, gridTemplate.mTitle) && Objects.equals(this.mHeaderAction, gridTemplate.mHeaderAction) && Objects.equals(this.mSingleList, gridTemplate.mSingleList) && Objects.equals(this.mActionStrip, gridTemplate.mActionStrip) && Objects.equals(this.mActions, gridTemplate.mActions) && this.mItemSize == gridTemplate.mItemSize && this.mItemImageShape == gridTemplate.mItemImageShape && Objects.equals(this.mHeader, gridTemplate.mHeader);
    }

    @Deprecated
    public ActionStrip getActionStrip() {
        return this.mActionStrip;
    }

    public List<Action> getActions() {
        return this.mActions;
    }

    public Header getHeader() {
        Header header = this.mHeader;
        if (header != null) {
            return header;
        }
        if (this.mTitle == null && this.mHeaderAction == null && this.mActionStrip == null) {
            return null;
        }
        Header.Builder builder = new Header.Builder();
        CarText carText = this.mTitle;
        if (carText != null) {
            builder.setTitle(carText);
        }
        Action action = this.mHeaderAction;
        if (action != null) {
            builder.setStartHeaderAction(action);
        }
        ActionStrip actionStrip = this.mActionStrip;
        if (actionStrip != null) {
            Iterator<Action> it = actionStrip.getActions().iterator();
            while (it.hasNext()) {
                builder.addEndHeaderAction(it.next());
            }
        }
        return builder.build();
    }

    @Deprecated
    public Action getHeaderAction() {
        return this.mHeaderAction;
    }

    public int getItemImageShape() {
        return this.mItemImageShape;
    }

    public int getItemSize() {
        return this.mItemSize;
    }

    public ItemList getSingleList() {
        return this.mSingleList;
    }

    @Deprecated
    public CarText getTitle() {
        return this.mTitle;
    }

    public int hashCode() {
        return Objects.hash(Boolean.valueOf(this.mIsLoading), this.mTitle, this.mHeaderAction, this.mSingleList, this.mActionStrip, Integer.valueOf(this.mItemSize), Integer.valueOf(this.mItemImageShape), this.mHeader);
    }

    public boolean isLoading() {
        return this.mIsLoading;
    }

    public String toString() {
        return "GridTemplate";
    }

    private GridTemplate() {
        this.mIsLoading = false;
        this.mTitle = null;
        this.mHeaderAction = null;
        this.mSingleList = null;
        this.mActionStrip = null;
        this.mActions = Collections.EMPTY_LIST;
        this.mItemSize = 1;
        this.mItemImageShape = 1;
        this.mHeader = null;
    }
}
